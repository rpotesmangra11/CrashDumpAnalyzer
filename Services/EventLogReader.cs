using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace CrashDumpAnalyzer.Services
{
    public static class EventLogReader
    {
        public static void ExportEvents(
            DateTime windowStart,
            DateTime windowEnd,
            string outputFilePath)
        {
            var seenEvents = new HashSet<string>();
            var lines = new List<string>();

            ReadLog("Application", windowStart, windowEnd, seenEvents, lines);
            ReadLog("System", windowStart, windowEnd, seenEvents, lines);

            if (lines.Count == 0)
            {
                lines.Add("No events found in the specified time window.");
            }

            File.WriteAllLines(outputFilePath, lines);
        }

        private static void ReadLog(
            string logName,
            DateTime windowStart,
            DateTime windowEnd,
            HashSet<string> seenEvents,
            List<string> output)
        {
            using (EventLog log = new EventLog(logName))
            {
                foreach (EventLogEntry entry in log.Entries)
                {
                    if (entry.TimeGenerated < windowStart ||
                        entry.TimeGenerated > windowEnd)
                        continue;

                    // Unique key to avoid duplicates
                    string eventKey =
                        $"{logName}|{entry.Source}|{entry.InstanceId}|{entry.TimeGenerated}";

                    if (seenEvents.Contains(eventKey))
                        continue;

                    seenEvents.Add(eventKey);

                    output.Add(
                        $"[{logName}] {entry.TimeGenerated}\n" +
                        $"Source: {entry.Source}\n" +
                        $"Event ID: {entry.InstanceId}\n" +
                        $"Type: {entry.EntryType}\n" +
                        $"Message:\n{entry.Message}\n" +
                        new string('-', 50));
                }
            }
        }
    }
}
