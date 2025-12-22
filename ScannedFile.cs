using System;

namespace FilesystemScanner
{
    public class ScannedFile
    {
        public string Name { get; }
        public string FullPath { get; }
        public long SizeBytes { get; }
        public DateTime LastModified { get; }
        public string Extension { get; }
        public bool IsHidden { get; }
        public FileCategoryBase Category { get; }

        public bool HasExtension => !string.IsNullOrWhiteSpace(Extension);

        public ScannedFile(string name, string fullPath, long sizeBytes,
                           DateTime lastModified, string extension,
                           bool isHidden, FileCategoryBase category)
        {
            Name = name;
            FullPath = fullPath;
            SizeBytes = sizeBytes;
            LastModified = lastModified;
            Extension = extension;
            IsHidden = isHidden;
            Category = category;
        }
    }
}
