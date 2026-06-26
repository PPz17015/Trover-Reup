using CloudinaryDotNet.Actions;

namespace TimTroProMaxApplication.Services
{
    public interface ICloudinaryService
    {
        Task<ImageUploadResult> UploadImageAsync(IFormFile file, string folder = "listings");
        Task<ImageUploadResult> UploadImageAsync(Stream stream, string fileName, string folder = "listings");
        Task<DeletionResult> DeleteImageAsync(string publicId);
        Task<List<ImageUploadResult>> UploadMultipleImagesAsync(List<IFormFile> files, string folder = "listings");
        string GetImageUrl(string publicId, int? width = null, int? height = null, string? crop = null, string? quality = null);
    }
}
