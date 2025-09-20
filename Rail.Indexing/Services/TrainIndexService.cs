using Rail.Indexing.Abstractions;
using Rail.Indexing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rail.Indexing.Services
{
    public class TrainIndexService
    {
        private readonly ITrainIndexNormalizer _normalizer;

        public TrainIndexService(ITrainIndexNormalizer normalizer)
        {
            _normalizer = normalizer;
        }

        public TrainIndexResult Normalize(string rawIndex)
        {
            return _normalizer.Normalize(rawIndex);
        }
    }
}
