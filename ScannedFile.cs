using System;
using System.IO;

namespace FilesystemScanner
{
    public class ScannedFile
    {
        public string Name { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public DateTime LastModified { get; set; }
        public string Extension { get; set; } = string.Empty;
        public bool IsHidden { get; set; }
        public FileCategory Category { get; set; }

        public static ScannedFile FromFileInfo(FileInfo info, FileCategorizer categorizer)
        {
            return new ScannedFile
            {
                Name = info.Name,
                FullPath = info.FullName,
                SizeBytes = info.Length,
                LastModified = info.LastWriteTime,
                Extension = info.Extension.ToLowerInvariant(),
                IsHidden = info.Attributes.HasFlag(FileAttributes.Hidden),
                Category = categorizer.Categorize(info.Extension.ToLowerInvariant())
            };
        }
    }
}
