using DiscoverEgypt.API.Data;
using DiscoverEgypt.API.Repositories;
using DiscoverEgypt.API.Service;
using Microsoft.EntityFrameworkCore;

namespace DiscoverEgypt.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins("http://127.0.0.1:5500")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            // Add services to the container.

            builder.Services.AddControllers();

            // Database
            builder.Services.AddDbContext<DiscoverEgyptDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            // Dependency Injection
            builder.Services.AddScoped<IPlaceRepository, PlaceRepository>();
            builder.Services.AddScoped<IPlaceService, PlaceService>();
            builder.Services.AddScoped<ISeedData, SeedData>();

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Data Seeding
            using (var scope = app.Services.CreateScope())
            {
                var seeder = scope.ServiceProvider.GetRequiredService<ISeedData>();
                await seeder.SeedAsync();
            }

            // Configure the HTTP request pipeline.

            if (app.Environment.IsDevelopment())
            {
                object value = app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors("AllowFrontend");
            app.UseStaticFiles(); // Enable serving images


            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}