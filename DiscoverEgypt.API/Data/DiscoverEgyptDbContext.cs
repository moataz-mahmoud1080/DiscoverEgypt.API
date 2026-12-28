using DiscoverEgypt.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DiscoverEgypt.API.Data
{
    public class DiscoverEgyptDbContext : DbContext
    {
        public DiscoverEgyptDbContext(
            DbContextOptions<DiscoverEgyptDbContext> options)
            : base(options)
        {
        }

        public DbSet<Place> Places { get; set; }
    }
}