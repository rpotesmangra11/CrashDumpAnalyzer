using System;
using System.Linq;
using CrashDumpAnalyzer.Models;

namespace CrashDumpAnalyzer.Services
{
    public class CrashParser
    {
        public CrashMetadata Parse(string crashText)
        {
            CrashMetadata meta = new CrashMetadata();

            var lines = crashText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string line in lines)
            {
                if (line.Contains("ExceptionCode"))
                    meta.ExceptionCode = line.Split(':').Last().Trim();

                if (line.Contains("FaultingModule"))
                    meta.FaultingModule = line.Split(':').Last().Trim();

                if (line.StartsWith("  "))
                    meta.StackFrames.Add(line.Trim());
            }

            return meta;
        }
    }
}
