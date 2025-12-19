using System.Text.RegularExpressions;

namespace CrashDumpAnalyzer.Services
{
    public static class CrashSanitizer
    {
        public static string Sanitize(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            string s = text;

            // Windows user paths
            s = Regex.Replace(s, @"[A-Z]:\\Users\\[^\\]+\\", @"C:\Users\<REDACTED>\", RegexOptions.IgnoreCase);

            // Any absolute Windows path
            s = Regex.Replace(s, @"[A-Z]:\\[^\s""<>|]+", "<PATH_REDACTED>", RegexOptions.IgnoreCase);

            // UNC paths \\server\share\...
            s = Regex.Replace(s, @"\\\\[^\s\\]+\\[^\s]+", "<UNC_PATH_REDACTED>", RegexOptions.IgnoreCase);

            // IPv4
            s = Regex.Replace(s, @"\b\d{1,3}(\.\d{1,3}){3}\b", "<IP_REDACTED>");

            // Emails
            s = Regex.Replace(s, @"\b[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}\b", "<EMAIL_REDACTED>", RegexOptions.IgnoreCase);

            // Hex addresses like 0x7ff...
            s = Regex.Replace(s, @"0x[0-9a-fA-F]+", "<ADDR>");

            // Very long hex blobs (hashes, keys, etc.)
            s = Regex.Replace(s, @"\b[a-fA-F0-9]{32,}\b", "<HEX_REDACTED>");

            return s;
        }
    }
}
