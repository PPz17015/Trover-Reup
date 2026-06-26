using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimTroProMaxApplication.Services;

namespace TimTroProMaxApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ImageController : ControllerBase
    {
        private readonly ICloudinaryService _cloudinaryService;
        private readonly ILogger<ImageController> _logger;

        public ImageController(ICloudinaryService cloudinaryService, ILogger<ImageController> logger)
        {
            _cloudinaryService = cloudinaryService;
            _logger = logger;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new { error = "Không có file được chọn" });
                }

                if (file.Length > 3 * 1024 * 1024) // 3MB limit
                {
                    return BadRequest(new { error = "File quá lớn. Kích thước tối đa là 3MB" });
                }

                if (!file.ContentType.StartsWith("image/"))
                {
                    return BadRequest(new { error = "Chỉ chấp nhận file ảnh" });
                }

                var result = await _cloudinaryService.UploadImageAsync(file, "listings");
                
                return Ok(new
                {
                    success = true,
                    url = result.SecureUrl.ToString(),
                    publicId = result.PublicId,
                    fileName = file.FileName
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading image to Cloudinary");
                return StatusCode(500, new { error = "Có lỗi xảy ra khi upload ảnh" });
            }
        }

        [HttpPost("upload-multiple")]
        public async Task<IActionResult> UploadMultipleImages(List<IFormFile> files)
        {
            try
            {
                if (files == null || files.Count == 0)
                {
                    return BadRequest(new { error = "Không có file được chọn" });
                }

                if (files.Count > 12)
                {
                    return BadRequest(new { error = "Tối đa 12 ảnh" });
                }

                var validFiles = files.Where(f => f.Length > 0 && f.Length <= 3 * 1024 * 1024 && f.ContentType.StartsWith("image/")).ToList();
                
                if (validFiles.Count == 0)
                {
                    return BadRequest(new { error = "Không có file ảnh hợp lệ" });
                }

                var results = await _cloudinaryService.UploadMultipleImagesAsync(validFiles, "listings");
                
                var response = results.Select((result, index) => new
                {
                    success = true,
                    url = result.SecureUrl.ToString(),
                    publicId = result.PublicId,
                    fileName = validFiles[index].FileName,
                    index = index
                }).ToList();

                return Ok(new
                {
                    success = true,
                    images = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading multiple images to Cloudinary");
                return StatusCode(500, new { error = "Có lỗi xảy ra khi upload ảnh" });
            }
        }

        [HttpDelete("delete/{publicId}")]
        public async Task<IActionResult> DeleteImage(string publicId)
        {
            try
            {
                if (string.IsNullOrEmpty(publicId))
                {
                    return BadRequest(new { error = "PublicId không hợp lệ" });
                }

                var result = await _cloudinaryService.DeleteImageAsync(publicId);
                
                if (result.Result == "ok")
                {
                    return Ok(new { success = true, message = "Xóa ảnh thành công" });
                }
                else
                {
                    return BadRequest(new { error = "Không thể xóa ảnh" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting image from Cloudinary: {PublicId}", publicId);
                return StatusCode(500, new { error = "Có lỗi xảy ra khi xóa ảnh" });
            }
        }
    }
}
