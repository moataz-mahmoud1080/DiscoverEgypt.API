using DiscoverEgypt.API.DTOs;
using DiscoverEgypt.API.Models;
using DiscoverEgypt.API.Repositories;

namespace DiscoverEgypt.API.Service
{
    public class PlaceService : IPlaceService
    {
        private readonly IPlaceRepository _placeRepository;

        public PlaceService(IPlaceRepository placeRepository)
        {
            _placeRepository = placeRepository;
        }
        public async Task<IReadOnlyList<PlaceDto>> GetAllPlacesAsync(CancellationToken ct = default)
        {
            var place = await _placeRepository.GetAllPlacesAsync(ct);
            if(place == null || !place.Any())
            {
                return new List<PlaceDto>();
            }
            var placeDtos = place.Select(p => new PlaceDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Category = p.Category,
                Location = p.Location,
                Image = p.Image
            }).ToList();

            return placeDtos;


        }

        public async Task<PlaceDetailsDto?> GetPlaceByIdAsync(int id, CancellationToken ct = default)
        {
            var place =await _placeRepository.GetPlaceByIdAsync(id, ct);
            if (place == null)
            {
                return null;
            }
           var placeDetailsDto = new PlaceDetailsDto
           {
                Id = place.Id,
                Name = place.Name,
                Description = place.Description,
                Category = place.Category,
                Location = place.Location,
                Image = place.Image,
                Builder = place.Builder,
                Significance = place.Significance,
                Period = place.Period

           };
            return placeDetailsDto;

        }

        public async Task<IReadOnlyList<PlaceDto>> GetByCategoryAsync(string category, CancellationToken ct = default)
        {
            var categoryPlaces = await _placeRepository.GetByCategoryAsync(category, ct);
            if (categoryPlaces == null || !categoryPlaces.Any())
            {
                return new List<PlaceDto>();
            }
            var placeDtos = categoryPlaces.Select(p => new PlaceDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Category = p.Category,
                Location = p.Location,
                Image = p.Image
            }).ToList();

            return placeDtos;

        }


        public async Task<IReadOnlyList<PlaceDto>> SearchAsync(string searchValue, CancellationToken ct = default)
        {
            if(string.IsNullOrWhiteSpace(searchValue))
            {
                return [];
            }
            var searchResults = await _placeRepository.SearchAsync(searchValue, ct);
            if(searchResults == null || !searchResults.Any())
            {
                return new List<PlaceDto>();
            }
            var placeDtos = searchResults.Select(p => new PlaceDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Category = p.Category,
                Location = p.Location,
                Image = p.Image
            }).ToList();

            return placeDtos;
        }
    }
}
