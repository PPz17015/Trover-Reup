using Microsoft.AspNetCore.Mvc;

namespace TimTroProMaxApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly ILogger<TestController> _logger;

        public TestController(ILogger<TestController> logger)
        {
            _logger = logger;
        }

        [HttpPost("simple")]
        public IActionResult TestSimple()
        {
            try
            {
                _logger.LogInformation("=== TestSimple API Called ===");
                
                var result = new
                {
                    success = true,
                    message = "Simple test successful via API",
                    timestamp = DateTime.Now
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Simple test failed");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost("validation")]
        public IActionResult TestValidation()
        {
            try
            {
                _logger.LogInformation("=== TestValidation API Called ===");
                
                var result = new
                {
                    success = true,
                    message = "Validation test successful via API",
                    timestamp = DateTime.Now
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Validation test failed");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost("update")]
        public IActionResult TestUpdate()
        {
            try
            {
                _logger.LogInformation("=== TestUpdate API Called ===");
                
                var result = new
                {
                    success = true,
                    message = "Update test successful via API",
                    timestamp = DateTime.Now
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Update test failed");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
