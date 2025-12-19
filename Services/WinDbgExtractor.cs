using CrashDumpAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CrashDumpAnalyzer.Services
{
    public class WinDbgSupportSummary
    {
        public string ExceptionCode { get; set; }
        public string ExceptionText { get; set; }
        public string FaultingModule { get; set; }
        public string ImageName { get; set; }
        public List<string> TopFrames { get; set; } = new List<string>();
        public string BucketId { get; set; }
        public string FailureHash { get; set; }

        // Optional: your product module prefix
        public string ProductPrefix { get; set; } = "CrashDumpAnalyzer";
    }

    public static class WinDbgExtractor
    {
        public static WinDbgSupportSummary Extract(string windbgText, int maxFrames = 10)
        {
            var summary = new WinDbgSupportSummary();
            if (string.IsNullOrWhiteSpace(windbgText))
                return summary;

            // EXCEPTION_CODE
            var exLine = MatchValue(windbgText, @"^\s*EXCEPTION_CODE:\s*(.+)$");
            if (!string.IsNullOrEmpty(exLine))
            {
                summary.ExceptionText = exLine.Trim();

                var code = Regex.Match(exLine, @"0x[0-9a-fA-F]{8}");
                if (code.Success)
                    summary.ExceptionCode = code.Value;
            }

            summary.FaultingModule =
                MatchValue(windbgText, @"^\s*FAULTING_MODULE:\s*(.+)$")?.Trim();

            summary.ImageName =
                MatchValue(windbgText, @"^\s*IMAGE_NAME:\s*(.+)$")?.Trim();

            summary.BucketId =
                MatchValue(windbgText, @"^\s*FAILURE_BUCKET_ID:\s*(.+)$")?.Trim();

            summary.FailureHash =
                MatchValue(windbgText, @"^\s*FAILURE_ID_HASH:\s*(.+)$")?.Trim();

            // Stack frames
            summary.TopFrames = ExtractStackFrames(windbgText)
                .Distinct()
                .Take(maxFrames)
                .ToList();

            return summary;
        }

        public static string DetermineOrigin(
            WinDbgSupportSummary s,
            string productPrefixOrModule = null)
        {
            string product =
                string.IsNullOrWhiteSpace(productPrefixOrModule)
                    ? s.ProductPrefix
                    : productPrefixOrModule;

            bool hasProductFrame = s.TopFrames.Any(f =>
                f.StartsWith(product + "!", StringComparison.OrdinalIgnoreCase) ||
                f.StartsWith(product + ".", StringComparison.OrdinalIgnoreCase) ||
                f.IndexOf(product, StringComparison.OrdinalIgnoreCase) >= 0);

            string mod = (s.FaultingModule ?? s.ImageName ?? "").ToLowerInvariant();

            if (hasProductFrame)
                return "Our product (likely)";

            if (LooksLikeDriverOrOS(mod))
                return "OS/driver-level (likely)";

            return "Third-party / external library (likely)";
        }

        private static bool LooksLikeDriverOrOS(string module)
        {
            if (string.IsNullOrWhiteSpace(module))
                return false;

            string[] osModules =
            {
                "ntdll",
                "kernel32",
                "kernelbase",
                "win32k",
                "ucrtbase"
            };

            if (osModules.Any(m => module.StartsWith(m)))
                return true;

            if (module.EndsWith(".sys"))
                return true;

            return false;
        }

        private static string MatchValue(string text, string pattern)
        {
            var m = Regex.Match(text, pattern, RegexOptions.Multiline);
            return m.Success ? m.Groups[1].Value : null;
        }

        private static IEnumerable<string> ExtractStackFrames(string text)
        {
            var stackMatch = Regex.Match(
                text,
                @"STACK_TEXT:\s*(?<stack>.*?)(\r?\n\r?\n|\Z)",
                RegexOptions.Singleline);

            if (!stackMatch.Success)
                yield break;

            var stackBlock = stackMatch.Groups["stack"].Value;

            foreach (var line in stackBlock.Split(
                new[] { "\r\n", "\n" },
                StringSplitOptions.RemoveEmptyEntries))
            {
                var tok = Regex.Match(
                    line,
                    @"([A-Za-z0-9_.-]+![-A-Za-z0-9_.$<>]+)");

                if (tok.Success)
                    yield return tok.Groups[1].Value;
            }
        }
    }
}
