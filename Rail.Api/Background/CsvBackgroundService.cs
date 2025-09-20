using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rail.Api.Services.Interfaces;

namespace Rail.Api.Background
{
    public class CsvBackgroundService : BackgroundService
    {
        private readonly ILogger<CsvBackgroundService> _logger;
        private readonly ICsvBackgroundQueue _queue;
        private readonly IServiceProvider _serviceProvider;

        public CsvBackgroundService(ILogger<CsvBackgroundService> logger, ICsvBackgroundQueue queue, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _queue = queue;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("CSV background service started");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    if (_queue.TryDequeue(out var filePath) && !string.IsNullOrWhiteSpace(filePath))
                    {
                        using var scope = _serviceProvider.CreateScope();
                        var service = scope.ServiceProvider.GetRequiredService<ITrainService>();
                        _logger.LogInformation("Processing CSV file {Path}", filePath);
                        await service.ProcessCsvFileAsync(filePath!, stoppingToken);
                        try { System.IO.File.Delete(filePath!); } catch { }
                    }
                    else
                    {
                        await Task.Delay(500, stoppingToken);
                    }
                }
                catch (OperationCanceledException)
                {
                    
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in CSV background service loop");
                    await Task.Delay(1000, stoppingToken);
                }
            }
            _logger.LogInformation("CSV background service stopped");
        }
    }
}


