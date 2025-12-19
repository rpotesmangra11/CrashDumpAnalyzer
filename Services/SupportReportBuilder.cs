using CrashDumpAnalyzer.Models;
using System.Text;

namespace CrashDumpAnalyzer.Services
{
    public static class SupportReportBuilder
    {
        public static string Build(WinDbgSupportSummary summary)
        {
            var sb = new StringBuilder();

            sb.AppendLine("=== Crash Analysis ===");
            sb.AppendLine();

            if (!string.IsNullOrWhiteSpace(summary.ImageName))
            {
                sb.AppendLine("Process:");
                sb.AppendLine(summary.ImageName);
                sb.AppendLine();
            }

            sb.AppendLine("Exception:");
            sb.AppendLine("c0000005 — Access Violation");
            sb.AppendLine();

            sb.AppendLine("What this means:");
            sb.AppendLine(
                "The application attempted to read or write memory that it did not have access to. " +
                "This commonly occurs due to invalid pointers, null objects, or file access failures.");
            sb.AppendLine();

            if (!string.IsNullOrWhiteSpace(summary.FaultingModule))
            {
                sb.AppendLine("Faulting Module:");
                sb.AppendLine(summary.FaultingModule);
                sb.AppendLine();
            }

            if (!string.IsNullOrWhiteSpace(summary.BucketId))
            {
                sb.AppendLine("Failure Bucket:");
                sb.AppendLine(summary.BucketId);
                sb.AppendLine();
            }

            sb.AppendLine("Recommended Support Checks:");
            sb.AppendLine("- Verify file and directory permissions for the affected path");
            sb.AppendLine("- Confirm the service account has read access");
            sb.AppendLine("- Check for AV / EDR / DLP software blocking file access");
            sb.AppendLine("- Ensure the file is not locked by another process");
            sb.AppendLine("- Review Event Viewer entries around the crash timestamp");
            sb.AppendLine();

            sb.AppendLine("Note:");
            sb.AppendLine("This report contains sanitized, non-identifying diagnostic data only.");

            return sb.ToString();
        }

    }
}
