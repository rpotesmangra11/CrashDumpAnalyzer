namespace CrashDumpAnalyzer.Models
{
    public class CrashSummary
    {
        public string ProcessName { get; set; }
        public string ExceptionCode { get; set; }
        public string ExceptionDescription { get; set; }
        public string FaultingModule { get; set; }
        public string FailureBucket { get; set; }
        public string Origin { get; set; }
    }
}
