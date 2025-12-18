using System;
using System.Collections.Generic;

namespace FilesystemScanner
{
    // Base class for all categories
    public abstract class FileCategoryBase
    {
        public string Name { get; }

        protected FileCategoryBase(string name)
        {
            Name = name;
        }

        // Every category must describe itself
        public abstract void Describe();
    }

    // Subclasses for each category
    public class ImageCategory : FileCategoryBase
    {
        public ImageCategory() : base("Image") { }

        public override void Describe()
        {
            Console.WriteLine("Image files: .png, .jpg, .jpeg, .gif");
        }

        public void OptimizeImage()
        {
            Console.WriteLine("Optimizing image for web...");
        }
    }

    public class AudioCategory : FileCategoryBase
    {
        public AudioCategory() : base("Audio") { }

        public override void Describe()
        {
            Console.WriteLine("Audio files: .mp3, .wav");
        }

        public void PlaySample()
        {
            Console.WriteLine("Playing audio sample...");
        }
    }

    public class VideoCategory : FileCategoryBase
    {
        public VideoCategory() : base("Video") { }

        public override void Describe()
        {
            Console.WriteLine("Video files: .mp4, .avi, .mov");
        }

        public void GenerateThumbnail()
        {
            Console.WriteLine("Generating video thumbnail...");
        }
    }

    public class DocumentCategory : FileCategoryBase
    {
        public DocumentCategory() : base("Document") { }

        public override void Describe()
        {
            Console.WriteLine("Document files: .pdf, .docx, .txt");
        }
    }

    public class ArchiveCategory : FileCategoryBase
    {
        public ArchiveCategory() : base("Archive") { }

        public override void Describe()
        {
            Console.WriteLine("Archive files: .zip, .rar");
        }
    }

    public class CodeCategory : FileCategoryBase
    {
        public CodeCategory() : base("Code") { }

        public override void Describe()
        {
            Console.WriteLine("Code files: .cs, .js, .html");
        }
    }

    public class OtherCategory : FileCategoryBase
    {
        public OtherCategory() : base("Other") { }

        public override void Describe()
        {
            Console.WriteLine("Other/unknown file types.");
        }
    }

    // FileCategorizer now returns category objects instead of enums
    public class FileCategorizer
    {
        private readonly Dictionary<string, Func<FileCategoryBase>> _map =
            new(StringComparer.OrdinalIgnoreCase)
            {
                // Images
                { ".png", () => new ImageCategory() },
                { ".jpg", () => new ImageCategory() },
                { ".jpeg", () => new ImageCategory() },
                { ".gif", () => new ImageCategory() },

                // Audio
                { ".mp3", () => new AudioCategory() },
                { ".wav", () => new AudioCategory() },

                // Video
                { ".mp4", () => new VideoCategory() },
                { ".avi", () => new VideoCategory() },
                { ".mov", () => new VideoCategory() },

                // Documents
                { ".pdf", () => new DocumentCategory() },
                { ".docx", () => new DocumentCategory() },
                { ".txt", () => new DocumentCategory() },

                // Archives
                { ".zip", () => new ArchiveCategory() },
                { ".rar", () => new ArchiveCategory() },

                // Code
                { ".cs", () => new CodeCategory() },
                { ".js", () => new CodeCategory() },
                { ".html", () => new CodeCategory() }
            };

        public FileCategoryBase Categorize(string extension)
        {
            if (_map.TryGetValue(extension, out var factory))
            {
                return factory();
            }
            return new OtherCategory();
        }
    }
}
