using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;

namespace FilesystemScanner
{
    public class ReportGenerator
    {
        private readonly IReadOnlyList<ScanResult> _results;

        public ReportGenerator(IEnumerable<ScanResult> results)
        {
            _results = (results ?? Array.Empty<ScanResult>()).ToList();
        }

        public void GenerateSummary()
        {
            Console.WriteLine("=== Scan Summary ===");

            long totalFiles = _results.Count;
            long totalBytes = _results.Sum(r => r.File.SizeBytes);
            int hiddenCount = _results.Count(r => r.File.IsHidden);
            int noExtensionCount = _results.Count(r => !r.File.HasExtension);

            Console.WriteLine($"Total files: {totalFiles}");
            Console.WriteLine($"Total size: {FormatBytes(totalBytes)}");
            Console.WriteLine($"Hidden files: {hiddenCount}");
            Console.WriteLine($"Files with no extension: {noExtensionCount}");

            Console.WriteLine("\nFiles per category:");
            var categories = _results
                .GroupBy(r => r.File.Category.Name)
                .OrderByDescending(g => g.Count());

            foreach (var g in categories)
                Console.WriteLine($"{g.Key}: {g.Count()}");

            Console.WriteLine("\nTop 10 largest files:");
            foreach (var r in _results.OrderByDescending(r => r.File.SizeBytes).Take(10))
                Console.WriteLine($"{FormatBytes(r.File.SizeBytes)} — {r.File.FullPath}");

            Console.WriteLine("\nTop 10 newest files:");
            foreach (var r in _results.OrderByDescending(r => r.File.LastModified).Take(10))
                Console.WriteLine($"{r.File.LastModified:yyyy-MM-dd HH:mm:ss} — {r.File.FullPath}");

            Console.WriteLine("\nTop 10 oldest files:");
            foreach (var r in _results.OrderBy(r => r.File.LastModified).Take(10))
                Console.WriteLine($"{r.File.LastModified:yyyy-MM-dd HH:mm:ss} — {r.File.FullPath}");
        }

        public string WriteJsonReport(string rootPath, DateTime timestamp, string outputDirectory)
        {
            Directory.CreateDirectory(outputDirectory);

            var dtoList = _results.Select(r => r.ToDto()).ToList();

            var summary = new
            {
                RootPath = rootPath,
                Timestamp = timestamp,
                TotalFiles = _results.Count,
                TotalSizeBytes = _results.Sum(r => r.File.SizeBytes),
                HiddenFiles = _results.Count(r => r.File.IsHidden),
                NoExtensionFiles = _results.Count(r => !r.File.HasExtension),
                CategoryCounts = _results
                    .GroupBy(r => r.File.Category.Name)
                    .ToDictionary(g => g.Key, g => g.Count()),
                LargestTop10 = _results
                    .OrderByDescending(r => r.File.SizeBytes)
                    .Take(10)
                    .Select(r => new { r.File.FullPath, r.File.SizeBytes }),
                NewestTop10 = _results
                    .OrderByDescending(r => r.File.LastModified)
                    .Take(10)
                    .Select(r => new { r.File.FullPath, r.File.LastModified }),
                OldestTop10 = _results
                    .OrderBy(r => r.File.LastModified)
                    .Take(10)
                    .Select(r => new { r.File.FullPath, r.File.LastModified })
            };

            var report = new
            {
                Summary = summary,
                Files = dtoList
            };

            var fileName = $"report_{timestamp:yyyy-MM-dd_HH-mm-ss}.json";
            var fullPath = Path.Combine(outputDirectory, fileName);

            var json = JsonSerializer.Serialize(report, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(fullPath, json);
            return fullPath;
        }

        private static string FormatBytes(long bytes)
        {
            const double KB = 1024.0;
            const double MB = KB * 1024;
            const double GB = MB * 1024;

            if (bytes >= GB) return $"{bytes / GB:0.00} GB";
            if (bytes >= MB) return $"{bytes / MB:0.00} MB";
            if (bytes >= KB) return $"{bytes / KB:0.00} KB";
            return $"{bytes} B";
        }
    }
}
