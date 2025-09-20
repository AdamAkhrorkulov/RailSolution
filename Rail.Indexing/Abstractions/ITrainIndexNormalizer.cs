using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Rail.Indexing.Models;

namespace Rail.Indexing.Abstractions
{
    public interface ITrainIndexNormalizer
    {
        TrainIndexResult Normalize(string rawIndex);
    }
}
