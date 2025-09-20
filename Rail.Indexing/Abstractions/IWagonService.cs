using Rail.Indexing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rail.Indexing.Abstractions
{
    public interface IWagonService
    {
        IEnumerable<Wagon> ReadFromCsv(string filePath);
        IEnumerable<TrainStats> GetStats(IEnumerable<Wagon> wagons);
        void PrintStats(IEnumerable<Wagon> wagons);
    }

}
