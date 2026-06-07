using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;

namespace GadgetHubAPI.Services
{
    public class FileUploadService
    {
        private readonly string _uploadPath;
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private readonly long _maxFileSize = 5 * 1024 * 1024; // 5MB

        public FileUploadService(IWebHostEnvironment environment)
        {
            _uploadPath = Path.Combine(environment.WebRootPath, "images", "products");
            
            // Create directory if it doesn't exist
            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
        }

        public async Task<string?> UploadProductImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            // Validate file size
            if (file.Length > _maxFileSize)
                throw new InvalidOperationException($"File size exceeds maximum allowed size of {_maxFileSize / (1024 * 1024)}MB");

            // Validate file extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
                throw new InvalidOperationException($"File type {extension} is not allowed. Allowed types: {string.Join(", ", _allowedExtensions)}");

            // Generate unique filename
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(_uploadPath, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return the URL path
            return $"/images/products/{fileName}";
        }

        public bool DeleteProductImage(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
                return false;

            try
            {
                var fileName = Path.GetFileName(imageUrl);
                var filePath = Path.Combine(_uploadPath, fileName);
                
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public bool ImageExists(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
                return false;

            var fileName = Path.GetFileName(imageUrl);
            var filePath = Path.Combine(_uploadPath, fileName);
            return File.Exists(filePath);
        }
    }
} 