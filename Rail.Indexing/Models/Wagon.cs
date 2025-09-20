using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rail.Indexing.Models
{
    public class Wagon
    {
        public string WagonNumber { get; set; } = string.Empty;
        public bool IsLoaded { get; set; }
        public int WeightKg { get; set; }
        public DateTime Date { get; set; }
        public string TrainIndexRaw { get; set; } = string.Empty;
    }
}
