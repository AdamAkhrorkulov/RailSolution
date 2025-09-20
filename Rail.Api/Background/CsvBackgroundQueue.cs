using System.Collections.Concurrent;

namespace Rail.Api.Background
{
    public interface ICsvBackgroundQueue
    {
        void Enqueue(string filePath);
        bool TryDequeue(out string? filePath);
    }

    public class CsvBackgroundQueue : ICsvBackgroundQueue
    {
        private readonly ConcurrentQueue<string> _queue = new ConcurrentQueue<string>();

        public void Enqueue(string filePath)
        {
            _queue.Enqueue(filePath);
        }

        public bool TryDequeue(out string? filePath)
        {
            var success = _queue.TryDequeue(out var path);
            filePath = path;
            return success;
        }
    }
}


