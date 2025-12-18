using System;
using System.Collections.Generic;
using System.Linq;

namespace FilesystemScanner
{
    public class ScanResult
    {
        public string RootPath { get; set; } = string.Empty;
        public DateTime ScanTimestamp { get; set; } = DateTime.Now;

        public int TotalFiles { get; set; }
        public long TotalSizeBytes { get; set; }
        public Dictionary<FileCategory, int> CategoryCounts { get; set; } = new();

        public List<ScannedFile> ScannedFiles { get; set; } = new();
        public List<string> Errors { get; set; } = new();

        public void FinalizeStats()
        {
            TotalFiles = ScannedFiles.Count;
            TotalSizeBytes = ScannedFiles.Sum(f => f.SizeBytes);

            CategoryCounts = ScannedFiles
                .GroupBy(f => f.Category)
                .ToDictionary(g => g.Key, g => g.Count());

            foreach (FileCategory cat in Enum.GetValues(typeof(FileCategory)))
            {
                if (!CategoryCounts.ContainsKey(cat))
                {
                    CategoryCounts[cat] = 0;
                }
            }
        }
    }
}
