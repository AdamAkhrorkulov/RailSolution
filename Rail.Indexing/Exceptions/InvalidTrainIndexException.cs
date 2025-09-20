using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rail.Indexing.Exceptions
{
    public class InvalidTrainIndexException : Exception
    {
        public InvalidTrainIndexException(string message) : base(message) { }
    }
}
