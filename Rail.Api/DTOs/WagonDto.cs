namespace Rail.Api.DTOs
{
    public class WagonDto
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public bool IsLoaded { get; set; }
        public int WeightKg { get; set; }
        public DateTime Date { get; set; }
        public string TrainIndexRaw { get; set; } = string.Empty;
    }
}
