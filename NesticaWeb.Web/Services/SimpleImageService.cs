using Microsoft.AspNetCore.Http;

namespace NesticaWeb.Services
{
    public class SimpleImageService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SimpleImageService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> SaveProductImageAsync(IFormFile imageFile, string webRootPath)
        {
            if (imageFile == null || imageFile.Length == 0)
                return "/images/default-product.jpg";

            // Validation
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                throw new ArgumentException("صيغة الملف غير مدعومة");

            if (imageFile.Length > 5 * 1024 * 1024)
                throw new ArgumentException("حجم الملف كبير جداً");

            var uploadsFolder = Path.Combine(webRootPath, "images", "products");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + extension;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            return $"/images/products/{uniqueFileName}";
        }
    }
}