using Eventra.Services.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Eventra.Services.Implementations
{
    public class LocalFileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LocalFileUploadService(IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            _env = env;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> UploadAsync(IFormFile file, string folder)
        {
            // مثلاً: wwwroot/uploads/thumbnails/
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(uploadsFolder);

            // اسم فريد للملف عشان متتعملش override
            var ext = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // بنرجع URL كامل: https://localhost:PORT/uploads/thumbnails/filename.jpg
            var request = _httpContextAccessor.HttpContext!.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}";
            return $"{baseUrl}/uploads/{folder}/{fileName}";
        }

        public async Task DeleteAsync(string fileUrl)
        {
            if (string.IsNullOrWhiteSpace(fileUrl)) return;

            try
            {
                // بنشيل الجزء اللي بعد /uploads/ من الـ URL
                var uri = new Uri(fileUrl);
                var relativePath = uri.AbsolutePath.TrimStart('/'); // uploads/thumbnails/xxx.jpg
                var fullPath = Path.Combine(_env.WebRootPath, relativePath.Replace('/', Path.DirectorySeparatorChar));

                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch
            {
                // لو الملف مش موجود نتجاهل الـ error
            }

            await Task.CompletedTask;
        }
    }
}