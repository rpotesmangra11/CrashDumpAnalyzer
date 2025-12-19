using System.Text;
using CrashDumpAnalyzer.Models;

namespace CrashDumpAnalyzer.Services
{
    public static class AiPayloadBuilder
    {
        /// <summary>
        /// Builds a sanitized, AI-safe payload containing only
        /// non-identifying diagnostic facts for analysis.
        /// </summary>
        public static string Build(
            WinDbgSupportSummary summary,
            string origin)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("=== Crash Analysis Summary (Sanitized) ===");
            sb.AppendLine();

            // Process / module info
            if (!string.IsNullOrWhiteSpace(summary.ImageName))
                sb.AppendLine("Process: " + summary.ImageName);

            if (!string.IsNullOrWhiteSpace(summary.FaultingModule))
                sb.AppendLine("Faulting Module: " + summary.FaultingModule);

            sb.AppendLine("Crash Origin: " + origin);

            // Exception details
            if (!string.IsNullOrWhiteSpace(summary.ExceptionCode))
                sb.AppendLine("Exception Code: " + summary.ExceptionCode);

            if (!string.IsNullOrWhiteSpace(summary.ExceptionText))
                sb.AppendLine("Exception Details: " + summary.ExceptionText);

            // Failure identity (safe)
            if (!string.IsNullOrWhiteSpace(summary.BucketId))
                sb.AppendLine("Failure Bucket: " + summary.BucketId);

            if (!string.IsNullOrWhiteSpace(summary.FailureHash))
                sb.AppendLine("Failure Hash: " + summary.FailureHash);

            sb.AppendLine();
            sb.AppendLine("Top Stack Frames:");

            if (summary.TopFrames != null && summary.TopFrames.Count > 0)
            {
                foreach (string frame in summary.TopFrames)
                {
                    sb.AppendLine("  - " + frame);
                }
            }
            else
            {
                sb.AppendLine("  (No stack frames available)");
            }

            sb.AppendLine();
            sb.AppendLine("Note:");
            sb.AppendLine(
                "This payload contains sanitized, non-identifying diagnostic data only. " +
                "No usernames, file paths, IPs, or memory contents are included.");

            return sb.ToString();
        }
    }
}
