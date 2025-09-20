namespace Rail.Api.DTOs
{
    public class TrainDto
    {
        public int Id { get; set; }
        public string NormalizedIndex { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<WagonDto> Wagons { get; set; } = new();
    }
}
