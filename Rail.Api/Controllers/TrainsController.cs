using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rail.Api.Data;
using Rail.Api.DTOs;
using Rail.Api.Models;
using Rail.Api.Services.Interfaces;
using Rail.Indexing.Services;

namespace Rail.Api.Controllers
{

    [ApiController]
    [Route("api/v1/[controller]")]
    public class TrainsController : ControllerBase
    {
        private readonly ITrainService _trainService;
        private readonly ILogger<TrainsController> _logger;

        public TrainsController(ITrainService trainService, ILogger<TrainsController> logger)
        {
            _trainService = trainService;
            _logger = logger;
        }

       
        // GET /api/v1/trains - список поездов с фильтрами, пагинацией и сортировкой
        
        [HttpGet]
        public async Task<ActionResult<PagedResult<TrainDto>>> GetTrains(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string sortBy = "CreatedAt",
            [FromQuery] string sortOrder = "desc",
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var parameters = new TrainQueryParameters
                {
                    Search = search,
                    Page = page,
                    PageSize = pageSize,
                    SortBy = sortBy,
                    SortOrder = sortOrder,
                    FromDate = fromDate,
                    ToDate = toDate
                };
                _logger.LogInformation("Listing trains page {Page} size {PageSize}", page, pageSize);
                var result = await _trainService.GetTrainsAsync(parameters, cancellationToken);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving trains");
                return BadRequest($"Error retrieving trains: {ex.Message}");
            }
        }

        
        // GET /api/v1/trains/{normalizedIndex}/stats - статистика по поезду
        
        [HttpGet("{normalizedIndex}/stats")]
        public async Task<ActionResult<TrainStatsDto>> GetTrainStats(string normalizedIndex, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Getting stats for {Index}", normalizedIndex);
                var stats = await _trainService.GetTrainStatsAsync(normalizedIndex, cancellationToken);

                if (stats == null)
                {
                    return NotFound($"Train with normalized index '{normalizedIndex}' not found");
                }

                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving stats for {Index}", normalizedIndex);
                return BadRequest($"Error retrieving stats: {ex.Message}");
            }
        }

        
    }
}

