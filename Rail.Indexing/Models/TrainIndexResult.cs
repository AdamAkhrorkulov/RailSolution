using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rail.Indexing.Models
{
    public class TrainIndexResult
    {
        public string StationFrom { get; }
        public string TrainNumber { get; }
        public string StationTo { get; }

        public string Normalized => $"{StationFrom} {TrainNumber} {StationTo}";

        public TrainIndexResult(string stationFrom, string trainNumber, string stationTo)
        {
            StationFrom = stationFrom;
            TrainNumber = trainNumber;
            StationTo = stationTo;
        }
    }
}
