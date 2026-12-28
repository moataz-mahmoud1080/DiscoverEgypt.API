namespace DiscoverEgypt.API.Data
{
    public interface ISeedData
    {
        Task SeedAsync(CancellationToken ct = default);

    }
}
