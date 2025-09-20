using FluentAssertions;
using Rail.Indexing.Models;
using Rail.Indexing.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rail.Indexing.Tests
{
    public class WagonFileServiceTests
    {
        private readonly WagonFileService _wagonService;

        public WagonFileServiceTests()
        {
            var trainService = new TrainIndexService(new DefaultTrainIndexNormalizer());
            _wagonService = new WagonFileService(trainService);
        }

        [Fact]
        public void ReadFromCsv_FileNotFound_ShouldThrow()
        {
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

            Action act = () => _wagonService.ReadFromCsv(path).ToList();

            act.Should().Throw<FileNotFoundException>();
        }

        [Fact]
        public void ReadFromCsv_ShouldParseValidRows_AndSkipInvalidOnes()
        {
            var tempFile = Path.GetTempFileName();
            try
            {
                File.WriteAllLines(tempFile, new[]
                {
                "WagonNumber,IsLoaded,WeightKg,Date,TrainIndexRaw",
                "W1,1,1000,2024-01-01,74785/35-69803",
                "W2,0,800,2024-01-02,74785-69803-35",
                "W3,1,notanumber,2024-01-03,88888/12-34567",
                "W4,1,1200,2024-01-04" // invalid, too few columns
            });

                var wagons = _wagonService.ReadFromCsv(tempFile).ToList();

                wagons.Should().HaveCount(3);
                wagons[0].WagonNumber.Should().Be("W1");
                wagons[1].IsLoaded.Should().BeFalse();
                wagons[2].WeightKg.Should().Be(0); // fallback for invalid int
            }
            finally
            {
                File.Delete(tempFile);
            }
        }

        [Fact]
        public void GetStats_ShouldGroupAndAggregateCorrectly()
        {
            var wagons = new List<Wagon>
            {
                new Wagon { WagonNumber = "1", IsLoaded = true,  WeightKg = 100, TrainIndexRaw = "74785/35-69803" },
                new Wagon { WagonNumber = "2", IsLoaded = false, WeightKg = 200, TrainIndexRaw = "74785-69803-35" },
                new Wagon { WagonNumber = "3", IsLoaded = true,  WeightKg = 300, TrainIndexRaw = "88888/12-34567" }
            };

            var stats = _wagonService.GetStats(wagons).ToList();

            stats.Should().HaveCount(2);

            var expectedIndex1 = new DefaultTrainIndexNormalizer().Normalize("74785/35-69803").Normalized;
            var expectedIndex2 = new DefaultTrainIndexNormalizer().Normalize("88888/12-34567").Normalized;

            var firstTrain = stats.First(s => s.NormalizedIndex == expectedIndex1);
            firstTrain.TotalWagons.Should().Be(2);
            firstTrain.LoadedCount.Should().Be(1);
            firstTrain.EmptyCount.Should().Be(1);
            firstTrain.TotalWeight.Should().Be(300);

            var secondTrain = stats.First(s => s.NormalizedIndex == expectedIndex2);
            secondTrain.TotalWagons.Should().Be(1);
            secondTrain.TotalWeight.Should().Be(300);
        }

        [Fact]
        public void PrintStats_ShouldWriteOutputToConsole()
        {
            var wagons = new List<Wagon>
        {
            new Wagon { WagonNumber = "1", IsLoaded = true, WeightKg = 100, TrainIndexRaw = "74785/35-69803" }
        };

            using var sw = new StringWriter();
            Console.SetOut(sw);

            _wagonService.PrintStats(wagons);

            var output = sw.ToString();
            output.Should().Contain("Train: 7478 035 6980");
            output.Should().Contain("Wagons: 1");
        }
    }
}
