using Rail.Indexing.Abstractions;
using Rail.Indexing.Exceptions;
using Rail.Indexing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rail.Indexing.Services
{
    public class DefaultTrainIndexNormalizer : ITrainIndexNormalizer
    {
        public TrainIndexResult Normalize(string rawIndex)
        {
            if (string.IsNullOrWhiteSpace(rawIndex))
            {
                throw new InvalidTrainIndexException("Train index cannot be empty.");
            }

            var parts = rawIndex.Split(new char[] { ' ', '-', '/', '_' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 3)
            {
                throw new InvalidTrainIndexException("Train index must contain exactly 3 parts.");
            }

            string stationFrom = NormalizeStation(parts[0]);
            string trainNumber;
            string stationTo;

            if (IsTrainNumber(parts[1]) && IsStation(parts[2]))
            {
                trainNumber = NormalizeTrainNumber(parts[1]);
                stationTo = NormalizeStation(parts[2]);
            }
            else if (IsStation(parts[1]) && IsTrainNumber(parts[2]))
            {
                stationTo = NormalizeStation(parts[1]);
                trainNumber = NormalizeTrainNumber(parts[2]);
            }
            else
            {
                throw new InvalidTrainIndexException("Invalid format: cannot distinguish train number and station code.");
            }

            return new TrainIndexResult(stationFrom, trainNumber, stationTo);
        }

        private static bool IsStation(string s)
        {
            // A station code must be all digits and have 4 or 5 characters
            if (!string.IsNullOrEmpty(s) && s.All(char.IsDigit))
            {
                if (s.Length == 4 || s.Length == 5)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsTrainNumber(string s)
        {
            // A train number must be all digits and have 2 or 3 characters
            if (!string.IsNullOrEmpty(s) && s.All(char.IsDigit))
            {
                if (s.Length == 2 || s.Length == 3)
                {
                    return true;
                }
            }
            return false;
        }

        private static string NormalizeStation(string s)
        {
            // If station code is 5 digits long, cut off the last digit
            if (s.Length == 5)
            {
                return s.Substring(0, 4);
            }
            else
            {
                return s;
            }
        }

        private static string NormalizeTrainNumber(string s)
        {
            // Always return a 3-digit string (pad with leading zeros if needed)
            if (s.Length == 2)
            {
                return s.PadLeft(3, '0');
            }
            else
            {
                return s;
            }
        }
    }
}
