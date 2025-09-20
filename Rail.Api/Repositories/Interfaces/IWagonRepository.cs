using Rail.Api.Models;

namespace Rail.Api.Repositories.Interfaces
{
    public interface IWagonRepository : IRepository<Wagon>
    {
        Task<IEnumerable<Wagon>> GetByTrainIdAsync(int trainId);
        Task<Wagon?> GetByNumberAsync(string number);
    }
}
