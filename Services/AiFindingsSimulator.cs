using CrashDumpAnalyzer.Models;

namespace CrashDumpAnalyzer.Services
{
    public static class AiFindingsSimulator
    {
        public static string Generate(WinDbgSupportSummary summary, string origin)
        {
            if (origin.Contains("Our product"))
            {
                return
                    "• Crash likely originated in our application code\n" +
                    "• Escalate to development team\n" +
                    "• Attach sanitized crash output";
            }

            if (origin.Contains("OS") || origin.Contains("driver"))
            {
                return
                    "• Crash appears OS or driver related\n" +
                    "• Recommend checking system drivers and Windows updates\n" +
                    "• Escalate to platform team if recurring";
            }

            return
                "• Crash did NOT originate in our application code\n" +
                "• Failure occurred inside a third-party library\n" +
                "• Escalate to vendor owning the faulting module\n" +
                "• No customer-identifying data detected";
        }
    }
}
