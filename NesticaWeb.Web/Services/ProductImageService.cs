using Nestica.Utility.Services; 

namespace NesticaWeb.Services
{
    public class ProductImageService : IProductImageService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductImageService(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<string> SaveProductImageAsync(IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                return GetDefaultProductImage();

            ValidateImageFile(imageFile);

            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            return $"/images/products/{uniqueFileName}";
        }


        public async Task<List<string>> SaveProductImagesAsync(List<IFormFile> imageFiles)
        {
            var imageUrls = new List<string>();

            if (imageFiles == null || !imageFiles.Any())
            {
                imageUrls.Add(GetDefaultProductImage());
                return imageUrls;
            }

            foreach (var imageFile in imageFiles)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var imageUrl = await SaveProductImageAsync(imageFile);
                    imageUrls.Add(imageUrl);
                }
            }

            return imageUrls;
        }

        public void DeleteProductImage(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl) || imageUrl == GetDefaultProductImage())
                return;

            try
            {
                var fileName = Path.GetFileName(imageUrl);
                var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products", fileName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting image: {ex.Message}");
            }
        }

        public string GetDefaultProductImage()
        {
            return "/images/default-product.jpg";
        }

        public bool IsImageFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            return allowedExtensions.Contains(extension) && file.Length <= (5 * 1024 * 1024);
        }

        private void ValidateImageFile(IFormFile file)
        {
            if (!IsImageFile(file))
                throw new ArgumentException("الملف غير مدعوم. يرجى تحميل صورة بصيغة JPG, JPEG, PNG, GIF أو WebP بحجم أقل من 5MB.");
        }
    }
}
    