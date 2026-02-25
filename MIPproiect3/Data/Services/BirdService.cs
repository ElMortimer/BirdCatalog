using System.Diagnostics;
using BirdCatalog.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace BirdCatalog.Data.Services;

public class BirdService
{
    public async Task<List<Bird>> GetAllBirdsAsync()
    {
        Trace.WriteLine("[BirdService] Getting all birds...");

        using var db = new BirdDbContext();

        var birds = await db.Birds
            .OrderBy(b => b.CommonName)
            .ToListAsync();

        Trace.WriteLine($"[BirdService] Found {birds.Count} birds");
        return birds;
    }

    public async Task<Bird?> GetBirdByIdAsync(int id)
    {
        using var db = new BirdDbContext();
        return await db.Birds.FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task SeedFromJsonIfEmptyAsync()
    {
        Trace.WriteLine("[BirdService] Checking if seed is needed...");

        using var db = new BirdDbContext();

        if (await db.Birds.AnyAsync())
        {
            Trace.WriteLine("[BirdService] Birds already exist, skipping seed");
            return;
        }

        try
        {
            var stream = await FileSystem.OpenAppPackageFileAsync("birds_ro.json");
            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync();

            var birdModels = JsonSerializer.Deserialize<List<BirdImportModel>>(json) ?? new List<BirdImportModel>();

            Trace.WriteLine($"[BirdService] Loaded {birdModels.Count} birds from JSON");

            foreach (var model in birdModels)
            {
                db.Birds.Add(new Bird
                {
                    CommonName = model.CommonName,
                    ScientificName = model.ScientificName,
                    Description = $"Romanian bird: {model.CommonName}",
                    ImageUrl = model.ImageUrl,
                    CategoryId = 1
                });
            }

            await db.SaveChangesAsync();
            Trace.WriteLine("[BirdService] Seed completed successfully");
        }
        catch (Exception ex)
        {
            Trace.WriteLine($"[BirdService] Seed failed: {ex.Message}");
            Console.WriteLine($"Error seeding birds: {ex.Message}");
        }
    }
    public async Task UpdateBirdAsync(int id, string commonName, string scientificName,
    string description, string imageUrl)
    {
        using var db = new BirdDbContext();
        var bird = await db.Birds.FindAsync(id);
        if (bird == null) throw new Exception("Bird not found");

        bird.CommonName = commonName;
        bird.ScientificName = scientificName;
        bird.Description = description;
        bird.ImageUrl = imageUrl;

        await db.SaveChangesAsync();
    }

    public async Task CreateBirdAsync(string commonName, string scientificName,
    string description, string imageUrl)
    {
        using var db = new BirdDbContext();
        var bird = new Bird
        {
            CommonName = commonName,
            ScientificName = scientificName,
            Description = description,
            ImageUrl = imageUrl
        };

        db.Birds.Add(bird);
        await db.SaveChangesAsync();
    }

    public async Task DeleteBirdAsync(int id)
    {
        using var db = new BirdDbContext();
        var bird = await db.Birds.FindAsync(id);
        if (bird != null)
        {
            db.Birds.Remove(bird);
            await db.SaveChangesAsync();
        }
    }
}