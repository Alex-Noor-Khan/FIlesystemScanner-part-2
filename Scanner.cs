using System;
using System.Collections.Generic;
using System.IO;

namespace FilesystemScanner
{
    public class Scanner
    {
        private readonly FileCategorizer _categorizer;
        private readonly ScanLogger _logger;

        public Scanner(FileCategorizer categorizer, ScanLogger logger)
        {
            _categorizer = categorizer ?? throw new ArgumentNullException(nameof(categorizer));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public List<ScanResult> ScanDirectory(string rootPath, bool recursive = true)
        {
            var results = new List<ScanResult>();
            var option = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;

            try
            {
                foreach (var filePath in Directory.EnumerateFiles(rootPath, "*", option))
                {
                    try
                    {
                        var info = new FileInfo(filePath);
                        var extension = Path.GetExtension(filePath);
                        var category = _categorizer.Categorize(extension);
                        var isHidden = (info.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden;

                        var scanned = new ScannedFile(
                            info.Name,
                            info.FullName,
                            info.Exists ? info.Length : 0,
                            info.Exists ? info.LastWriteTime : DateTime.MinValue,
                            extension ?? string.Empty,
                            isHidden,
                            category
                        );

                        results.Add(new ScanResult(scanned));
                    }
                    catch (UnauthorizedAccessException uaex)
                    {
                        _logger.Log("UnauthorizedAccessException", filePath, uaex.Message);
                    }
                    catch (IOException ioex)
                    {
                        _logger.Log("IOException", filePath, ioex.Message);
                    }
                    catch (Exception ex)
                    {
                        _logger.Log("Exception", filePath, ex.Message);
                    }
                }
            }
            catch (UnauthorizedAccessException uaex)
            {
                _logger.Log("UnauthorizedAccessException", rootPath, uaex.Message);
            }
            catch (DirectoryNotFoundException dnex)
            {
                _logger.Log("DirectoryNotFoundException", rootPath, dnex.Message);
            }
            catch (IOException ioex)
            {
                _logger.Log("IOException", rootPath, ioex.Message);
            }
            catch (Exception ex)
            {
                _logger.Log("Exception", rootPath, ex.Message);
            }

            return results;
        }
    }
}
