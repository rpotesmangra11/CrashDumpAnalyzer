using CrashDumpAnalyzer.Models;

namespace CrashDumpAnalyzer.Services
{
    public class CrashAnalyzer
    {
        public AnalysisResult Analyze(CrashMetadata meta)
        {
            AnalysisResult result = new AnalysisResult();

            if (meta.ExceptionCode == "c0000005")
            {
                result.Summary = "Access violation detected.";
                result.RootCause = "Invalid memory access (likely null pointer or freed memory).";
                result.Recommendation = "Review pointer usage and recent code changes.";
                result.Confidence = 0.85;
            }
            else
            {
                result.Summary = "Unknown crash type.";
                result.RootCause = "Insufficient data to determine root cause.";
                result.Recommendation = "Collect additional crash details.";
                result.Confidence = 0.40;
            }

            return result;
        }
    }
}
