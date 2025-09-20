using Rail.Api.DTOs;

namespace Rail.Api.Services.Interfaces
{
    public interface ITrainService
    {
        Task<IEnumerable<TrainDto>> GetAllTrainsAsync(CancellationToken cancellationToken = default);
        Task<TrainDto?> GetTrainByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<TrainDto?> GetTrainByNormalizedIndexAsync(string normalizedIndex, CancellationToken cancellationToken = default);
        Task<TrainStatsDto?> GetTrainStatsAsync(string normalizedIndex, CancellationToken cancellationToken = default);
        Task<string> CreateTestDataAsync();
        Task<string> ProcessCsvUploadAsync(IFormFile file, CancellationToken cancellationToken = default);
        Task<string> ProcessCsvFileAsync(string filePath, CancellationToken cancellationToken = default);
        Task ClearAllDataAsync();
        Task<PagedResult<TrainDto>> GetTrainsAsync(TrainQueryParameters parameters, CancellationToken cancellationToken = default);
    }
}
