using System;
using System.Collections.Generic;
using System.Linq;

namespace FilesystemScanner
{
    public class ScanResult
    {
        public ScannedFile File { get; }

        public ScanResult(ScannedFile file)
        {
            File = file ?? throw new ArgumentNullException(nameof(file));
        }

        public void Print()
        {
            Console.WriteLine($"{File.FullPath} -> {File.Category.Name} ({File.SizeBytes} bytes, modified {File.LastModified:yyyy-MM-dd HH:mm:ss})");
            File.Category.Describe();
        }

        public ScanResultDto ToDto()
        {
            return new ScanResultDto
            {
                Name = File.Name,
                FullPath = File.FullPath,
                SizeBytes = File.SizeBytes,
                LastModified = File.LastModified,
                Extension = File.Extension,
                IsHidden = File.IsHidden,
                Category = File.Category.Name
            };
        }
    }

    public class ScanResultDto
    {
        public string Name { get; set; } = "";
        public string FullPath { get; set; } = "";
        public long SizeBytes { get; set; }
        public DateTime LastModified { get; set; }
        public string Extension { get; set; } = "";
        public bool IsHidden { get; set; }
        public string Category { get; set; } = "";
    }
}
