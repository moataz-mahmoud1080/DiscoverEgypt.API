using DiscoverEgypt.API.Data;
using DiscoverEgypt.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DiscoverEgypt.API.Repositories
{
    public class PlaceRepository : IPlaceRepository
    {
        private readonly DiscoverEgyptDbContext _context;
        public PlaceRepository(DiscoverEgyptDbContext context)
        {
            _context = context;
        }
        public async Task<IReadOnlyList<Place>> GetAllPlacesAsync(CancellationToken ct = default)
        => await _context.Places.AsNoTracking().ToListAsync(ct);
        
        public async Task<Place?> GetPlaceByIdAsync(int id, CancellationToken ct = default)      
           => await _context.Places.AsNoTracking() .FirstOrDefaultAsync(p => p.Id == id, ct);
        
        public async Task<IReadOnlyList<Place>> GetByCategoryAsync(string category, CancellationToken ct = default)
         => await _context.Places.Where(p => p.Category == category).AsNoTracking().ToListAsync(ct);
        
        public async Task<IReadOnlyList<Place>> SearchAsync(string searchValue, CancellationToken ct = default)
         => await _context.Places
                .Where(p => p.Name.Contains(searchValue) || p.Description.Contains(searchValue) ||p.Location.Contains(searchValue))
                .AsNoTracking()
                .ToListAsync(ct);
        
    }
  
}
