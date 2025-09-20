using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rail.Api.Background;

namespace Rail.Api.Controllers
{
    [ApiController]
    [Route("api/v1/upload")]
    public class UploadController : ControllerBase
    {
        private readonly ICsvBackgroundQueue _queue;
        private readonly ILogger<UploadController> _logger;

        public UploadController(ICsvBackgroundQueue queue, ILogger<UploadController> logger)
        {
            _queue = queue;
            _logger = logger;
        }


        [HttpPost("csv")]
        public async Task<IActionResult> UploadCsv(IFormFile file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("Please select a CSV file to upload");
            }
            if (!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Only CSV files are allowed");
            }

            var tempPath = Path.Combine(Path.GetTempPath(), $"upload_{Guid.NewGuid()}.csv");
            await using (var stream = System.IO.File.Create(tempPath))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            _queue.Enqueue(tempPath);
            _logger.LogInformation("Enqueued CSV file {Path}", tempPath);
            return Accepted(new { Message = "File accepted for background processing" });
        }
    }
}


