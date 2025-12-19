namespace CrashDumpAnalyzer.Models
{
    public class AnalysisResult
    {
        public string Summary { get; set; }
        public string RootCause { get; set; }
        public string Recommendation { get; set; }
        public double Confidence { get; set; }
    }
}
