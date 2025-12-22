using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace FilesystemScanner
{
    public class ScanLogger
    {
        private readonly List<LogEntry> _entries = new();

        public bool HasEntries => _entries.Count > 0;
        public int Count => _entries.Count;

        public void Log(string type, string path, string message)
        {
            _entries.Add(new LogEntry
            {
                Type = type,
                Path = path,
                Message = message,
                Timestamp = DateTime.Now
            });
        }

        public string WriteLog(DateTime timestamp, string outputDirectory)
        {
            Directory.CreateDirectory(outputDirectory);

            var fileName = $"scan_log_{timestamp:yyyy-MM-dd_HH-mm-ss}.json";
            var fullPath = Path.Combine(outputDirectory, fileName);

            var json = JsonSerializer.Serialize(_entries, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(fullPath, json);
            return fullPath;
        }
    }

    public class LogEntry
    {
        public string Type { get; set; } = "";
        public string Path { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime Timestamp { get; set; }
    }
}
