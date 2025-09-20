namespace Rail.Api.Models
{
    public class Wagon
    {
        public int Id { get; set; }                   
        public string Number { get; set; } = string.Empty;        
        public bool IsLoaded { get; set; }             
        public int WeightKg { get; set; }             
        public DateTime Date { get; set; }            
        public string TrainIndexRaw { get; set; } = string.Empty; 

        public int TrainId { get; set; }              
        public Train Train { get; set; } = null!;     
    }
}
