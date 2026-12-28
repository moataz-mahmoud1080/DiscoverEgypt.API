using System.Text.Json;
using DiscoverEgypt.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DiscoverEgypt.API.Data
{
    public class SeedData(
        DiscoverEgyptDbContext dbContext,
        ILogger<SeedData> logger) : ISeedData
    {
        public async Task SeedAsync(CancellationToken ct = default)
        {
            var seedPath = Path.Combine(
                AppContext.BaseDirectory,
                "DataSeed");

            await SeedIfEmptyAsync<Place>(
                seedPath,
                "places.json",
                ct);

            await dbContext.Database.OpenConnectionAsync(ct);

            try
            {
                await dbContext.Database.ExecuteSqlRawAsync(
                    "SET IDENTITY_INSERT dbo.Places ON", ct);

                try
                {
                    var result = await dbContext.SaveChangesAsync(ct);

                    if (result > 0)
                        logger.LogInformation("{Count} Rows Added", result);
                    else
                        logger.LogInformation("Database Already Seeded");
                }
                finally
                {
                    await dbContext.Database.ExecuteSqlRawAsync(
                        "SET IDENTITY_INSERT dbo.Places OFF");
                }
            }
            finally
            {
                await dbContext.Database.CloseConnectionAsync();
            }
        }
        private async Task SeedIfEmptyAsync<T>(
            string root,
            string fileName,
            CancellationToken ct = default)
            where T : class
        {
            if (await dbContext.Set<T>().AnyAsync(ct))
                return;

            var filePath = Path.Combine(root, fileName);

            if (!File.Exists(filePath))
            {
                logger.LogError("File {FilePath} does not exist", filePath);
                return;
            }

            await using var fileStream = File.OpenRead(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var items = await JsonSerializer.DeserializeAsync<List<T>>(
                fileStream,
                options,
                ct);

            if (items?.Any() == true)
                dbContext.Set<T>().AddRange(items);
        }
    }
}