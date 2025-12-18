using System;

namespace FilesystemScanner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("⚡ Filesystem Scanner Utility");
            Console.WriteLine("-----------------------------");

            Console.Write("Enter a folder path: ");
            string? path = Console.ReadLine();

            if (!string.IsNullOrEmpty(path) && System.IO.Directory.Exists(path))
            {
                FileCategorizer categorizer = new FileCategorizer();
                Scanner scanner = new Scanner(categorizer);

                ScanResult result = scanner.ExecuteScan(path);

                ReportGenerator generator = new ReportGenerator();
                generator.PrintSummary(result);
                generator.GenerateReports(result);
            }
            else
            {
                Console.WriteLine("Error: Directory does not exist.");
            }
        }
    }
}
