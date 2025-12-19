using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace CrashDumpAnalyzer.Services
{
    public class WinDbgRunner
    {
        private readonly string _cdbPath;
        private const int TIMEOUT_MS = 30_000; // 30 seconds

        // Auto-detect constructor
        public WinDbgRunner()
        {
            _cdbPath = WinDbgLocator.LocateCdbExe();

            if (string.IsNullOrEmpty(_cdbPath))
                throw new FileNotFoundException(
                    "WinDbg (cdb.exe) was not found.\n\n" +
                    "Please install the Windows SDK and select:\n" +
                    "'Debugging Tools for Windows'.");
        }


        public string AnalyzeDump(string dumpPath)
        {
            if (!File.Exists(dumpPath))
                throw new FileNotFoundException("Dump file not found", dumpPath);

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = _cdbPath,
                Arguments = $"-z \"{dumpPath}\" -c \"!analyze -v; q\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (Process process = new Process())
            {
                process.StartInfo = psi;
                StringBuilder output = new StringBuilder();

                process.Start();

                // Read output safely
                output.Append(process.StandardOutput.ReadToEnd());
                output.Append(process.StandardError.ReadToEnd());

                // Timeout protection
                if (!process.WaitForExit(TIMEOUT_MS))
                {
                    try { process.Kill(); } catch { }
                    throw new TimeoutException("WinDbg analysis timed out.");
                }

                if (process.ExitCode != 0 && output.Length == 0)
                {
                    throw new InvalidOperationException(
                        "WinDbg failed to analyze the dump file.");
                }

                return output.ToString();
            }
        }

        // Locate cdb.exe in common SDK locations
        private static string LocateCdbExe()
        {
            string[] possiblePaths =
            {
                @"C:\Program Files (x86)\Windows Kits\10\Debuggers\x64\cdb.exe",
                @"C:\Program Files\Windows Kits\10\Debuggers\x64\cdb.exe",
                @"C:\Program Files (x86)\Windows Kits\8.1\Debuggers\x64\cdb.exe",
                @"C:\Program Files (x86)\Windows Kits\10\Debuggers\x86\cdb.exe"
            };

            foreach (string path in possiblePaths)
            {
                if (File.Exists(path))
                    return path;
            }

            return null;
        }
    }
}
