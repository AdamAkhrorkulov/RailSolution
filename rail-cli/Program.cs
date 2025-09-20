using Rail.Indexing.Abstractions;
using Rail.Indexing.Exceptions;
using Rail.Indexing.Services;

namespace rail_cli
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ITrainIndexNormalizer normalizer = new DefaultTrainIndexNormalizer();
            var trainService = new TrainIndexService(normalizer);
            var fileService = new WagonFileService(trainService);

            if (args.Length == 0)
            {
                Console.WriteLine("Usage:");
                Console.WriteLine("  rail-cli normalize <rawIndex>");
                Console.WriteLine("  rail-cli stats --file <path>");
                return;
            }

            if (args[0] == "normalize" && args.Length > 1)
            {
                try
                {
                    var result = trainService.Normalize(args[1]);
                    Console.WriteLine(result.Normalized);
                }
                catch (InvalidTrainIndexException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
            else if (args[0] == "stats" && args.Length > 2 && args[1] == "--file")
            {
                try
                {
                    var wagons = fileService.ReadFromCsv(args[2]);
                    fileService.PrintStats(wagons);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Invalid command.");
            }
        }
    }
}
