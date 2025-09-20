using Microsoft.EntityFrameworkCore;
using Rail.Api.Models;

namespace Rail.Api.Data
{
    public class RailDbContext : DbContext
    {
        public RailDbContext(DbContextOptions<RailDbContext> options) : base(options)
        {
        }

        public DbSet<Train> Trains { get; set; }
        public DbSet<Wagon> Wagons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Make NormalizedIndex unique - no duplicate trains
            modelBuilder.Entity<Train>()
                .HasIndex(t => t.NormalizedIndex)
                .IsUnique();

            // One train has many wagons
            modelBuilder.Entity<Train>()
                .HasMany(t => t.Wagons)
                .WithOne(w => w.Train)
                .HasForeignKey(w => w.TrainId);
        }
    }
}
