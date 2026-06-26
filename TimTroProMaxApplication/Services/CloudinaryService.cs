using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;

namespace TimTroProMaxApplication.Services
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;
        private readonly ILogger<CloudinaryService> _logger;

        public CloudinaryService(IOptions<CloudinarySettings> options, ILogger<CloudinaryService> logger)
        {
            _logger = logger;
            var settings = options.Value;
            
            // Validate Cloudinary settings
            if (string.IsNullOrEmpty(settings.CloudName) || settings.CloudName == "Root")
            {
                throw new InvalidOperationException("Cloudinary CloudName is not configured properly. Please check appsettings.json");
            }
            
            if (string.IsNullOrEmpty(settings.ApiKey) || string.IsNullOrEmpty(settings.ApiSecret))
            {
                throw new InvalidOperationException("Cloudinary API credentials are not configured properly. Please check appsettings.json");
            }
            
            var account = new Account(
                settings.CloudName,
                settings.ApiKey,
                settings.ApiSecret
            );
            
            _cloudinary = new Cloudinary(account);
            _logger.LogInformation("Cloudinary service initialized with cloud name: {CloudName}", settings.CloudName);
        }

        public async Task<ImageUploadResult> UploadImageAsync(IFormFile file, string folder = "listings")
        {
            const int maxRetries = 3;
            const int baseDelayMs = 1000;
            
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                try
                {
                    using var stream = file.OpenReadStream();
                    return await UploadImageAsync(stream, file.FileName, folder);
                }
                catch (Exception ex) when (attempt < maxRetries - 1)
                {
                    var delay = baseDelayMs * (int)Math.Pow(2, attempt); // Exponential backoff
                    _logger.LogWarning(ex, "Upload attempt {Attempt} failed for {FileName}, retrying in {Delay}ms", 
                        attempt + 1, file.FileName, delay);
                    await Task.Delay(delay);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "All upload attempts failed for {FileName} after {Attempts} attempts", 
                        file.FileName, maxRetries);
                    throw;
                }
            }
            
            throw new InvalidOperationException($"Upload failed after {maxRetries} attempts");
        }

        public async Task<ImageUploadResult> UploadImageAsync(Stream stream, string fileName, string folder = "listings")
        {
            try
            {
                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(fileName, stream),
                    Folder = folder,
                    PublicId = $"{folder}/{Guid.NewGuid():N}",
                    Overwrite = true,
                    Transformation = new Transformation()
                        .Width(1200)
                        .Height(800)
                        .Crop("limit")
                        .Quality("auto")
                        .FetchFormat("auto")
                };

                var result = await _cloudinary.UploadAsync(uploadParams);
                
                if (result.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    throw new Exception($"Cloudinary upload failed: {result.Error?.Message}");
                }

                _logger.LogInformation("Successfully uploaded image {PublicId} to Cloudinary", result.PublicId);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading image {FileName} to Cloudinary", fileName);
                throw;
            }
        }

        public async Task<DeletionResult> DeleteImageAsync(string publicId)
        {
            try
            {
                var deleteParams = new DeletionParams(publicId)
                {
                    ResourceType = ResourceType.Image
                };

                var result = await _cloudinary.DestroyAsync(deleteParams);
                
                if (result.Result == "ok")
                {
                    _logger.LogInformation("Successfully deleted image {PublicId} from Cloudinary", publicId);
                }
                else
                {
                    _logger.LogWarning("Failed to delete image {PublicId} from Cloudinary: {Result}", publicId, result.Result);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting image {PublicId} from Cloudinary", publicId);
                throw;
            }
        }

        public async Task<List<ImageUploadResult>> UploadMultipleImagesAsync(List<IFormFile> files, string folder = "listings")
        {
            var results = new List<ImageUploadResult>();
            var tasks = new List<Task<ImageUploadResult>>();

            foreach (var file in files)
            {
                tasks.Add(UploadImageAsync(file, folder));
            }

            try
            {
                var uploadResults = await Task.WhenAll(tasks);
                results.AddRange(uploadResults);
                
                _logger.LogInformation("Successfully uploaded {Count} images to Cloudinary", results.Count);
                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading multiple images to Cloudinary");
                throw;
            }
        }

        public string GetImageUrl(string publicId, int? width = null, int? height = null, string? crop = null, string? quality = null)
        {
            try
            {
                var transformation = new Transformation();
                
                if (width.HasValue) transformation = transformation.Width(width.Value);
                if (height.HasValue) transformation = transformation.Height(height.Value);
                if (!string.IsNullOrEmpty(crop)) transformation = transformation.Crop(crop);
                if (!string.IsNullOrEmpty(quality)) transformation = transformation.Quality(quality);
                
                return _cloudinary.Api.UrlImgUp.Transform(transformation).BuildUrl(publicId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating image URL for {PublicId}", publicId);
                throw;
            }
        }
    }

    public class CloudinarySettings
    {
        public string CloudName { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public string ApiSecret { get; set; } = string.Empty;
    }
}
