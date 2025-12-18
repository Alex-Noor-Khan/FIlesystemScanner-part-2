using System;
using System.IO;

namespace FilesystemScanner
{
    public class Scanner
    {
        private readonly FileCategorizer _categorizer;

        public Scanner(FileCategorizer categorizer)
        {
            _categorizer = categorizer;
        }

        public ScanResult ExecuteScan(string path)
        {
            ScanResult result = new ScanResult { RootPath = path };

            try
            {
                ScanDirectory(path, result);
                result.FinalizeStats();
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Critical error scanning {path}: {ex.Message}");
            }

            return result;
        }

        private void ScanDirectory(string path, ScanResult result)
        {
            try
            {
                foreach (var filePath in Directory.GetFiles(path))
                {
                    FileInfo info = new FileInfo(filePath);
                    ScannedFile scanned = ScannedFile.FromFileInfo(info, _categorizer);
                    result.ScannedFiles.Add(scanned);
                }

                foreach (var subDir in Directory.GetDirectories(path))
                {
                    ScanDirectory(subDir, result);
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Error scanning {path}: {ex.Message}");
            }
        }
    }
}
