using System;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace FilesystemScanner
{
    public class ReportGenerator
    {
        private static string FormatBytes(long bytes)
        {
            string[] suffix = { "B", "KB", "MB", "GB", "TB" };
            double size = bytes;
            int i = 0;
            while (size >= 1024 && i < suffix.Length - 1)
            {
                size /= 1024;
                i++;
            }
            return $"{size:0.##} {suffix[i]}";
        }

        public void PrintSummary(ScanResult result)
        {
            Console.WriteLine("\n=============================================");
            Console.WriteLine("           ⚡ FILE SYSTEM SCAN SUMMARY");
            Console.WriteLine("=============================================");

            Console.WriteLine($"\nRoot Path: {result.RootPath}");
            Console.WriteLine($"Scan Timestamp: {result.ScanTimestamp}");
            Console.WriteLine($"Total Files Scanned: {result.TotalFiles}");
            Console.WriteLine($"Total Combined Size: {FormatBytes(result.TotalSizeBytes)}");
            Console.WriteLine($"Total Errors Logged: {result.Errors.Count}");

            int hiddenCount = result.ScannedFiles.Count(f => f.IsHidden);
            int noExtensionCount = result.ScannedFiles.Count(f => string.IsNullOrEmpty(f.Extension));

            Console.WriteLine($"Hidden Files Count: {hiddenCount}");
            Console.WriteLine($"Files with No Extension: {noExtensionCount}");

            Console.WriteLine("\nCategory Breakdown:");
            foreach (var kvp in result.CategoryCounts.OrderByDescending(k => k.Value))
            {
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
            }

            Console.WriteLine("\n--- Largest Files (Top 10) ---");
            foreach (var f in result.ScannedFiles.OrderByDescending(f => f.SizeBytes).Take(10))
            {
                Console.WriteLine($"  {FormatBytes(f.SizeBytes)} - {f.Name} ({f.FullPath})");
            }

            Console.WriteLine("\n--- Most Recently Modified Files (Top 10) ---");
            foreach (var f in result.ScannedFiles.OrderByDescending(f => f.LastModified).Take(10))
            {
                Console.WriteLine($"  {f.LastModified} - {f.Name} ({f.FullPath})");
            }
        }


        public void GenerateReports(ScanResult result)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");

            string jsonReportPath = $"report_{timestamp}.json";
            SaveJsonFile(jsonReportPath, result);

            string logFilePath = $"scan_log_{timestamp}.json";
            SaveJsonFile(logFilePath, result.Errors);

            Console.WriteLine($"\nReports saved:");
            Console.WriteLine($"  JSON Report: {jsonReportPath}");
            Console.WriteLine($"  Error Log:   {logFilePath}");
        }

        private void SaveJsonFile<T>(string filePath, T data)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string jsonString = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, jsonString);
        }
    }
}
