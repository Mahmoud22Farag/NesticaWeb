using Microsoft.AspNetCore.Http;

namespace Nestica.Utility.Services
{
    public interface IProductImageService
    {
        Task<string> SaveProductImageAsync(IFormFile imageFile);
        Task<List<string>> SaveProductImagesAsync(List<IFormFile> imageFiles);
        void DeleteProductImage(string imageUrl);
        string GetDefaultProductImage();
        bool IsImageFile(IFormFile file);
    }
}