namespace Rail.Api.DTOs
{
    public class TrainQueryParameters
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortBy { get; set; } = "CreatedAt";
        public string SortOrder { get; set; } = "desc";
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
