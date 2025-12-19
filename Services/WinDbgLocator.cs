using System.IO;

namespace CrashDumpAnalyzer.Services
{
    public static class WinDbgLocator
    {
        public static string LocateCdbExe()
        {
            string[] possiblePaths =
            {
                @"C:\Program Files (x86)\Windows Kits\10\Debuggers\x64\cdb.exe",
                @"C:\Program Files\Windows Kits\10\Debuggers\x64\cdb.exe",
                @"C:\Program Files (x86)\Windows Kits\10\Debuggers\x86\cdb.exe",
                @"C:\Program Files\Windows Kits\8.1\Debuggers\x64\cdb.exe"
            };

            foreach (var path in possiblePaths)
            {
                if (File.Exists(path))
                    return path;
            }

            return null;
        }
    }
}
