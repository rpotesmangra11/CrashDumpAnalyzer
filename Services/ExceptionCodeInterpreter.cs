namespace CrashDumpAnalyzer.Services
{
    public static class ExceptionCodeInterpreter
    {
        public static string Describe(string exceptionCode)
        {
            if (string.IsNullOrWhiteSpace(exceptionCode))
                return "Unknown exception code.";

            switch (exceptionCode.ToLowerInvariant())
            {
                case "c0000005":
                case "0xc0000005":
                    return
                        "Access Violation\n" +
                        "- The application attempted to read or write invalid memory.\n" +
                        "- Common causes:\n" +
                        "  • Null pointer dereference\n" +
                        "  • Invalid object during error handling\n" +
                        "  • Use-after-free or corrupted state\n" +
                        "- Often associated with:\n" +
                        "  • Access denied during file I/O\n" +
                        "  • Antivirus / EDR interference\n" +
                        "  • Unexpected file system state";

                case "80000003":
                    return
                        "Breakpoint Exception\n" +
                        "- Typically indicates a debug break or assertion failure.";

                default:
                    return "No human-readable description available for this exception code.";
            }
        }
    }
}
