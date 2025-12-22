using System;
using System.IO;

namespace FilesystemScanner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var timestamp = DateTime.Now;
            var outputDir = Path.Combine(Environment.CurrentDirectory, "scan_outputs");

            string rootPath = GetValidPath(args);

            var logger = new ScanLogger();
            var categorizer = new FileCategorizer();
            var scanner = new Scanner(categorizer, logger);

            Console.WriteLine($"Scanning recursively: {rootPath}");
            var results = scanner.ScanDirectory(rootPath, recursive: true);

            var report = new ReportGenerator(results);
            report.GenerateSummary();

            Console.WriteLine("\nError Summary:");
            if (logger.HasEntries)
                Console.WriteLine($"{logger.Count} error(s) logged. See log file for details.");
            else
                Console.WriteLine("No errors encountered during scan.");

            var reportPath = report.WriteJsonReport(rootPath, timestamp, outputDir);
            var logPath = logger.WriteLog(timestamp, outputDir);

            Console.WriteLine();
            Console.WriteLine("=== Outputs ===");
            Console.WriteLine($"Report: {reportPath}");
            Console.WriteLine($"Log:    {logPath}");

            Console.WriteLine();
            Console.WriteLine("Done. Press any key to exit.");
            Console.ReadKey();
        }

        private static string GetValidPath(string[] args)
        {
            while (true)
            {
                string inputPath = (args != null && args.Length > 0)
                    ? args[0]
                    : PromptForPath();

                if (Directory.Exists(inputPath))
                    return inputPath;

                Console.WriteLine("Error: Path does not exist. Please try again.");
                args = Array.Empty<string>();
            }
        }

        private static string PromptForPath()
        {
            Console.Write("Enter directory path to scan: ");
            return Console.ReadLine() ?? string.Empty;
        }
    }
}
