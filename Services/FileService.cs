

namespace Deli.Services
{
    
    public interface IFileService {
        Task<(string? file , string? error)> Upload(IFormFile file);
        Task<(List<string>? files , string? error)> Upload(IFormFile[] files);
    }
    
    public class FileService  : IFileService
    {

        private static readonly string[] AllowedExtensions =
            { ".jpg", ".jpeg", ".png", ".webp", ".avif", ".gif", ".mp4", ".pdf", ".xlsx" };
        private const long MaxFileSize = 50 * 1024 * 1024;

        public async Task<(string? file , string? error)> Upload(IFormFile file) {
            var id = Guid.NewGuid();
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                return (null, $"File type {extension} is not allowed");
            if (file.Length > MaxFileSize)
                return (null, "File is larger than 50 MB");
            var fileName = $"{id}{extension}";

            var attachmentsDir = Path.Combine(Directory.GetCurrentDirectory(),
                "wwwroot", "Attachments");
            Directory.CreateDirectory(attachmentsDir);


            var path = Path.Combine(attachmentsDir, fileName);
            await using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            var filePath = Path.Combine("Attachments", fileName);
            return (filePath , null);
        }
        public async Task<(List<string> files , string? error)> Upload(IFormFile[] files)
        {
            var fileList = new List<string>();
            foreach (var file in files)
            { 
                var fileToAdd = await Upload(file);
                if (fileToAdd.error != null) return (null, fileToAdd.error);
                fileList.Add(fileToAdd.file!);
            }
            return (fileList , null);
        }
    }
}