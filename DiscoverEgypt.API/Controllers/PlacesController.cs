using DiscoverEgypt.API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DiscoverEgypt.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlacesController : ControllerBase
    {
        private readonly IPlaceService _placeService;

        public PlacesController(IPlaceService placeService)
        {
            _placeService = placeService;
        }


        [HttpGet]
        // GET: api/Places
        public async Task<IActionResult> GetAllPlaces(CancellationToken ct)
        {
            var places = await _placeService.GetAllPlacesAsync(ct);
            return Ok(places);
        }
        [HttpGet("{id:int}")]
        // GET: api/Places/id
        public async Task<IActionResult> GetPlaceById(int id, CancellationToken ct)
        {
            var place = await _placeService.GetPlaceByIdAsync(id, ct);
            if (place == null)
            {
                return NotFound();
            }
            return Ok(place);
        }
        //GET : /api/places/category/{category}
        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetByCategory(string category, CancellationToken ct)
        {
            var places = await _placeService.GetByCategoryAsync(category, ct);
            return Ok(places);
        }

        //Get:/api/places/search?searchValue=pyramids
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery]string searchValue, CancellationToken ct)
        {
            var places = await _placeService.SearchAsync(searchValue, ct);
            return Ok(places);
        }
    }
}
