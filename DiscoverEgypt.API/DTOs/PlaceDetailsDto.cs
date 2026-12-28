namespace DiscoverEgypt.API.DTOs
{
    public class PlaceDetailsDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Image { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string Period { get; set; } = string.Empty;

        public string Builder { get; set; } = string.Empty;

        public string Significance { get; set; } = string.Empty;
    }
}
