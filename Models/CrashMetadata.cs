using System.Collections.Generic;

namespace CrashDumpAnalyzer.Models
{
    public class CrashMetadata
    {
        public string ExceptionCode { get; set; }
        public string FaultingModule { get; set; }
        public List<string> StackFrames { get; set; } = new List<string>();
    }
}
