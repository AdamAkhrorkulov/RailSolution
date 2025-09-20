using Rail.Indexing.Abstractions;
using Rail.Indexing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rail.Indexing.Services
{
    public class WagonFileService : IWagonService
    {
        private readonly TrainIndexService _trainIndexService;

        public WagonFileService(TrainIndexService trainIndexService)
        {
            _trainIndexService = trainIndexService;
        }

        public IEnumerable<Wagon> ReadFromCsv(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            var wagons = new List<Wagon>();
            var lines = File.ReadAllLines(filePath).Skip(1); // skip header

            foreach (var line in lines)
            {
                var parts = line.Split(',');

                if (parts.Length < 5)
                    continue;

                wagons.Add(new Wagon
                {
                    WagonNumber = parts[0],
                    IsLoaded = parts[1] == "1",
                    WeightKg = int.TryParse(parts[2], out var w) ? w : 0,
                    Date = DateTime.Parse(parts[3]),
                    TrainIndexRaw = parts[4]
                });
            }

            return wagons;
        }

        public IEnumerable<TrainStats> GetStats(IEnumerable<Wagon> wagons)
        {
            var grouped = wagons.GroupBy(w =>
            {
                try
                {
                    return _trainIndexService.Normalize(w.TrainIndexRaw).Normalized;
                }
                catch
                {
                    return "INVALID";
                }
            });

            var stats = new List<TrainStats>();

            foreach (var group in grouped)
            {
                stats.Add(new TrainStats
                {
                    NormalizedIndex = group.Key,
                    TotalWagons = group.Count(),
                    LoadedCount = group.Count(w => w.IsLoaded),
                    EmptyCount = group.Count(w => !w.IsLoaded),
                    TotalWeight = group.Sum(w => w.WeightKg)
                });
            }

            return stats;
        }

        public void PrintStats(IEnumerable<Wagon> wagons)
        {
            var stats = GetStats(wagons);

            foreach (var s in stats)
            {
                Console.WriteLine($"Train: {s.NormalizedIndex}");
                Console.WriteLine($"  Wagons: {s.TotalWagons}");
                Console.WriteLine($"  Loaded: {s.LoadedCount}");
                Console.WriteLine($"  Empty: {s.EmptyCount}");
                Console.WriteLine($"  Total weight: {s.TotalWeight}");
                Console.WriteLine();
            }
        }
    }
}
