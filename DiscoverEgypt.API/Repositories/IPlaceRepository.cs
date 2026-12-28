using DiscoverEgypt.API.DTOs;
using DiscoverEgypt.API.Models;

namespace DiscoverEgypt.API.Repositories
{
    public interface IPlaceRepository
    {
        Task<IReadOnlyList<Place>> GetAllPlacesAsync(CancellationToken ct = default);
        Task<Place?> GetPlaceByIdAsync(int id, CancellationToken ct = default);
        Task<IReadOnlyList<Place>> GetByCategoryAsync(string category, CancellationToken ct = default);
        Task<IReadOnlyList<Place>> SearchAsync(string searchValue, CancellationToken ct = default);
    }
}
