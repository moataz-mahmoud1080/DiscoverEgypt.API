using DiscoverEgypt.API.DTOs;

namespace DiscoverEgypt.API.Service
{
    public interface IPlaceService
    {
        Task<IReadOnlyList<PlaceDto>> GetAllPlacesAsync(CancellationToken ct = default);
        Task<PlaceDetailsDto?> GetPlaceByIdAsync(int id, CancellationToken ct = default);
       Task<IReadOnlyList<PlaceDto>> GetByCategoryAsync(string category, CancellationToken ct = default);
        Task<IReadOnlyList<PlaceDto>> SearchAsync (string searchValue, CancellationToken ct = default);
    }
}
