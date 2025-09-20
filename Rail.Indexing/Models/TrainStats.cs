using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rail.Indexing.Models
{
    public class TrainStats
    {
        public string NormalizedIndex { get; set; } = string.Empty;
        public int TotalWagons { get; set; }
        public int LoadedCount { get; set; }
        public int EmptyCount { get; set; }
        public int TotalWeight { get; set; }
    }
}
