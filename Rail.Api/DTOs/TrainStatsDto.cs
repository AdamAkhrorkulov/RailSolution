namespace Rail.Api.DTOs
{
    public class TrainStatsDto
    {
        public string NormalizedIndex { get; set; } = string.Empty;
        public int TotalWagons { get; set; }
        public int LoadedCount { get; set; }
        public int EmptyCount { get; set; }
        public int TotalWeight { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
