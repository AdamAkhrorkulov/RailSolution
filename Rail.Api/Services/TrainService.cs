using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Rail.Api.DTOs;
using Rail.Api.Models;
using Rail.Api.Repositories.Interfaces;
using Rail.Api.Services.Interfaces;
using Rail.Indexing.Services;

namespace Rail.Api.Services
{
    public class TrainService : ITrainService
    {
        private readonly ITrainRepository _trainRepository;
        private readonly IWagonRepository _wagonRepository;
        private readonly TrainIndexService _trainIndexService;
        private readonly IMemoryCache _cache;
        private readonly ILogger<TrainService> _logger;

        public TrainService(ITrainRepository trainRepository, IWagonRepository wagonRepository, TrainIndexService trainIndexService, IMemoryCache cache, ILogger<TrainService> logger)
        {
            _trainRepository = trainRepository;
            _wagonRepository = wagonRepository;
            _trainIndexService = trainIndexService;
            _cache = cache;
            _logger = logger;
        }

        public async Task<IEnumerable<TrainDto>> GetAllTrainsAsync(CancellationToken cancellationToken = default)
        {
            var trains = await _trainRepository.GetAllWithWagonsAsync();

            return trains.Select(MapToDto);
        }

        public async Task<TrainDto?> GetTrainByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var train = await _trainRepository.GetWithWagonsAsync(id);

            return train == null ? null : MapToDto(train);
        }

        public async Task<TrainDto?> GetTrainByNormalizedIndexAsync(string normalizedIndex, CancellationToken cancellationToken = default)
        {
            var train = await _trainRepository.GetByNormalizedIndexAsync(normalizedIndex);

            return train == null ? null : MapToDto(train);
        }

        public async Task<TrainStatsDto?> GetTrainStatsAsync(string normalizedIndex, CancellationToken cancellationToken = default)
        {
            var cacheKey = $"train_stats:{normalizedIndex}";
            if (_cache.TryGetValue(cacheKey, out TrainStatsDto cached))
            {
                return cached;
            }

            var train = await _trainRepository.GetByNormalizedIndexAsync(normalizedIndex);

            if (train == null) return null;

            var wagons = await _wagonRepository.GetByTrainIdAsync(train.Id);

            var stats = new TrainStatsDto
            {
                NormalizedIndex = train.NormalizedIndex,
                TotalWagons = wagons.Count(),
                LoadedCount = wagons.Count(w => w.IsLoaded),
                EmptyCount = wagons.Count(w => !w.IsLoaded),
                TotalWeight = wagons.Sum(w => w.WeightKg),
                CreatedAt = train.CreatedAt
            };

            _cache.Set(cacheKey, stats, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60)
            });

            return stats;
        }

        public async Task<string> CreateTestDataAsync()
        {
            var rawTrainIndex = "1234/67-8901";

            var normalizedResult = _trainIndexService.Normalize(rawTrainIndex);
            var train = await _trainRepository.GetOrCreateAsync(normalizedResult.Normalized);

            if (await _wagonRepository.CountAsync(w => w.TrainId == train.Id) > 0)
            {
                return $"Train already exists with normalized index: {normalizedResult.Normalized}";
            }

            var wagons = new List<Wagon>
            {
                new Wagon
                {
                    Number = "W001_" + DateTime.Now.Ticks,
                    IsLoaded = true,
                    WeightKg = 1000,
                    Date = DateTime.UtcNow,
                    TrainIndexRaw = rawTrainIndex,
                    TrainId = train.Id
                },
                new Wagon
                {
                    Number = "W002_" + DateTime.Now.Ticks,
                    IsLoaded = false,
                    WeightKg = 0,
                    Date = DateTime.UtcNow,
                    TrainIndexRaw = rawTrainIndex,
                    TrainId = train.Id
                }
            };

            await _wagonRepository.AddRangeAsync(wagons);

            return $"Test data created successfully! Normalized index: {normalizedResult.Normalized}";
        }

        public async Task<string> ProcessCsvUploadAsync(IFormFile file, CancellationToken cancellationToken = default)
        {
            using var reader = new StreamReader(file.OpenReadStream());
            var content = await reader.ReadToEndAsync();
            var lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            if (lines.Length <= 1)
            {
                throw new ArgumentException("CSV file must contain a header and at least one data row");
            }

            var processedCount = 0;
            var errorCount = 0;
            var errors = new List<string>();

            // Skip header line
            for (int i = 1; i < lines.Length; i++)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    _logger.LogWarning("CSV processing cancelled at line {Line}", i + 1);
                    break;
                }
                var line = lines[i].Trim();
                if (string.IsNullOrEmpty(line)) continue;

                var parts = line.Split(',');

                if (parts.Length < 5)
                {
                    errors.Add($"Line {i + 1}: Invalid format - expected 5 columns");
                    errorCount++;
                    continue;
                }

                try
                {
                    var rawTrainIndex = parts[4].Trim();
                    var normalizedResult = _trainIndexService.Normalize(rawTrainIndex);
                    var train = await _trainRepository.GetOrCreateAsync(normalizedResult.Normalized);

                    var wagon = new Wagon
                    {
                        Number = parts[0].Trim(),
                        IsLoaded = parts[1].Trim() == "1",
                        WeightKg = int.TryParse(parts[2].Trim(), out var weight) ? weight : 0,
                        Date = DateTime.TryParse(parts[3].Trim(), out var date) ? date : DateTime.UtcNow,
                        TrainIndexRaw = rawTrainIndex,
                        TrainId = train.Id
                    };

                    await _wagonRepository.AddAsync(wagon);
                    _cache.Remove($"train_stats:{normalizedResult.Normalized}");
                    processedCount++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing CSV line {Line}", i + 1);
                    errors.Add($"Line {i + 1}: {ex.Message}");
                    errorCount++;
                }
            }

            return $"Processed {processedCount} records with {errorCount} errors";
        }

        public async Task<string> ProcessCsvFileAsync(string filePath, CancellationToken cancellationToken = default)
        {
            await using var stream = File.OpenRead(filePath);
            using var memory = new MemoryStream();
            await stream.CopyToAsync(memory, cancellationToken);
            memory.Position = 0;
            IFormFile formFile = new FormFile(memory, 0, memory.Length, "file", Path.GetFileName(filePath));
            return await ProcessCsvUploadAsync(formFile, cancellationToken);
        }

        public async Task ClearAllDataAsync()
        {
            var wagons = await _wagonRepository.GetAllAsync();
            await _wagonRepository.DeleteRangeAsync(wagons);

            var trains = await _trainRepository.GetAllAsync();
            await _trainRepository.DeleteRangeAsync(trains);
        }

        private static TrainDto MapToDto(Train train)
        {
            return new TrainDto
            {
                Id = train.Id,
                NormalizedIndex = train.NormalizedIndex,
                CreatedAt = train.CreatedAt,
                Wagons = train.Wagons.Select(w => new WagonDto
                {
                    Id = w.Id,
                    Number = w.Number,
                    IsLoaded = w.IsLoaded,
                    WeightKg = w.WeightKg,
                    Date = w.Date,
                    TrainIndexRaw = w.TrainIndexRaw
                }).ToList()
            };
        }

        public async Task<PagedResult<TrainDto>> GetTrainsAsync(TrainQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            var pagedResult = await _trainRepository.GetPagedAsync(parameters);

            var trainDtos = pagedResult.Data.Select(MapToDto);

            return new PagedResult<TrainDto>
            {
                Data = trainDtos,
                TotalCount = pagedResult.TotalCount,
                Page = pagedResult.Page,
                PageSize = pagedResult.PageSize
            };
        }
    }
}
