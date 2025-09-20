using Microsoft.EntityFrameworkCore;
using Rail.Api.Data;
using Rail.Api.Models;
using Rail.Api.Repositories.Interfaces;

namespace Rail.Api.Repositories
{
    public class WagonRepository : BaseRepository<Wagon>, IWagonRepository
    {
        public WagonRepository(RailDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Wagon>> GetByTrainIdAsync(int trainId)
        {
            return await _dbSet
                .Where(w => w.TrainId == trainId)
                .ToListAsync();
        }

        public async Task<Wagon?> GetByNumberAsync(string number)
        {
            return await _dbSet
                .Include(w => w.Train)
                .FirstOrDefaultAsync(w => w.Number == number);
        }
    }
}
