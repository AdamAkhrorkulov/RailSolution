using Rail.Api.DTOs;
using Rail.Api.Models;

namespace Rail.Api.Repositories.Interfaces
{
    public interface ITrainRepository : IRepository<Train>
    {
        Task<Train?> GetByNormalizedIndexAsync(string normalizedIndex);
        Task<Train?> GetWithWagonsAsync(int id);
        Task<IEnumerable<Train>> GetAllWithWagonsAsync();
        Task<Train> GetOrCreateAsync(string normalizedIndex);
        Task<PagedResult<Train>> GetPagedAsync(TrainQueryParameters parameters);
    }
}
