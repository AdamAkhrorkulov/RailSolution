using Microsoft.EntityFrameworkCore;
using Rail.Api.Data;
using Rail.Api.DTOs;
using Rail.Api.Models;
using Rail.Api.Repositories.Interfaces;

namespace Rail.Api.Repositories
{
    public class TrainRepository : BaseRepository<Train>, ITrainRepository
    {
        public TrainRepository(RailDbContext context) : base(context)
        {
        }

        public async Task<Train?> GetByNormalizedIndexAsync(string normalizedIndex)
        {
            return await _dbSet.FirstOrDefaultAsync(t => t.NormalizedIndex == normalizedIndex);
        }

        public async Task<Train?> GetWithWagonsAsync(int id)
        {
            return await _dbSet
                .Include(t => t.Wagons)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<Train>> GetAllWithWagonsAsync()
        {
            return await _dbSet
                .Include(t => t.Wagons)
                .ToListAsync();
        }

        public async Task<Train> GetOrCreateAsync(string normalizedIndex)
        {
            var train = await GetByNormalizedIndexAsync(normalizedIndex);

            if (train == null)
            {
                train = new Train
                {
                    NormalizedIndex = normalizedIndex,
                    CreatedAt = DateTime.UtcNow
                };
                return await AddAsync(train);
            }

            return train;
        }

        public async Task<PagedResult<Train>> GetPagedAsync(TrainQueryParameters parameters)
        {
            var query = _dbSet.Include(t => t.Wagons).AsQueryable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(parameters.Search))
            {
                query = query.Where(t => t.NormalizedIndex.Contains(parameters.Search));
            }

            // Apply date filters
            if (parameters.FromDate.HasValue)
            {
                query = query.Where(t => t.CreatedAt >= parameters.FromDate.Value);
            }

            if (parameters.ToDate.HasValue)
            {
                query = query.Where(t => t.CreatedAt <= parameters.ToDate.Value);
            }

            // Apply sorting
            switch (parameters.SortBy.ToLower())
            {
                case "normalizedindex":
                    query = parameters.SortOrder.ToLower() == "desc"
                        ? query.OrderByDescending(t => t.NormalizedIndex)
                        : query.OrderBy(t => t.NormalizedIndex);
                    break;
                case "createdat":
                    query = parameters.SortOrder.ToLower() == "desc"
                        ? query.OrderByDescending(t => t.CreatedAt)
                        : query.OrderBy(t => t.CreatedAt);
                    break;
                default:
                    query = query.OrderByDescending(t => t.CreatedAt);
                    break;
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply pagination
            var trains = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return new PagedResult<Train>
            {
                Data = trains,
                TotalCount = totalCount,
                Page = parameters.Page,
                PageSize = parameters.PageSize
            };
        }
    }
}
