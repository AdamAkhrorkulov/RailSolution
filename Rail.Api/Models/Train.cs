using Rail.Indexing.Models;

namespace Rail.Api.Models
{
    public class Train
    {
        public int Id { get; set; }                   
        public string NormalizedIndex { get; set; } = string.Empty;  
        public DateTime CreatedAt { get; set; }       

        public List<Wagon> Wagons { get; set; } = new List<Wagon>();
    }
}
