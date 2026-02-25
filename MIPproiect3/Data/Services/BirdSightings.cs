using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using BirdCatalog.Data.Entities;

namespace BirdCatalog.Data.Services;

public class BirdSightingService
{
    public async Task<List<BirdSighting>> GetUserSightingsAsync(int userId)
    {
        Trace.WriteLine($"[BirdSightingService] Getting sightings for user ID: {userId}");

        using var db = new BirdDbContext();

        var sightings = await db.BirdSightings
            .Include(s => s.Bird)
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.SightingDate)
            .ToListAsync();

        Trace.WriteLine($"[BirdSightingService] Found {sightings.Count} sightings for user");
        return sightings;
    }

    public async Task<BirdSighting> AddSightingAsync(int userId, int birdId, DateTime sightingDate,
        string location, string notes, int count)
    {
        Trace.WriteLine($"[BirdSightingService] Adding sighting for user {userId}, bird {birdId}");

        using var db = new BirdDbContext();

        var sighting = new BirdSighting();
        sighting.UserId = userId;
        sighting.BirdId = birdId;
        sighting.SightingDate = sightingDate;
        sighting.Location = location;
        sighting.Notes = notes;
        sighting.Count = count;

        db.BirdSightings.Add(sighting);
        await db.SaveChangesAsync();

        Trace.WriteLine($"[BirdSightingService] Sighting added with ID: {sighting.Id}");
        Console.WriteLine($"New sighting recorded at {location}");

        return sighting;
    }

    public async Task<List<BirdSighting>> GetSightingsByDateRangeAsync(int userId, DateTime startDate, DateTime endDate)
    {
        Trace.WriteLine($"[BirdSightingService] Getting sightings between {startDate} and {endDate}");

        using var db = new BirdDbContext();

        var sightings = await db.BirdSightings
            .Include(s => s.Bird)
            .Where(s => s.UserId == userId &&
                       s.SightingDate >= startDate &&
                       s.SightingDate <= endDate)
            .OrderByDescending(s => s.SightingDate)
            .ToListAsync();

        Trace.WriteLine($"[BirdSightingService] Found {sightings.Count} sightings in date range");
        return sightings;
    }

    public async Task<List<BirdSighting>> GetSightingsByLocationAsync(int userId, string location)
    {
        Trace.WriteLine($"[BirdSightingService] Searching sightings at location: {location}");

        using var db = new BirdDbContext();

        var sightings = await db.BirdSightings
            .Include(s => s.Bird)
            .Where(s => s.UserId == userId && s.Location.Contains(location))
            .OrderByDescending(s => s.SightingDate)
            .ToListAsync();

        Trace.WriteLine($"[BirdSightingService] Found {sightings.Count} sightings at location");
        return sightings;
    }

    public async Task<Dictionary<string, int>> GetUserStatisticsAsync(int userId)
    {
        Trace.WriteLine($"[BirdSightingService] Calculating statistics for user {userId}");

        using var db = new BirdDbContext();

        var stats = await db.BirdSightings
            .Include(s => s.Bird)
            .Where(s => s.UserId == userId)
            .GroupBy(s => s.Bird.CommonName)
            .Select(g => new
            {
                BirdName = g.Key,
                TotalSightings = g.Count()
            })
            .OrderByDescending(x => x.TotalSightings)
            .ToDictionaryAsync(x => x.BirdName, x => x.TotalSightings);

        Trace.WriteLine($"[BirdSightingService] Statistics calculated: {stats.Count} unique birds");
        return stats;
    }

    public async Task<List<string>> GetTopLocationsAsync(int userId, int topCount = 5)
    {
        Trace.WriteLine($"[BirdSightingService] Getting top {topCount} locations for user {userId}");

        using var db = new BirdDbContext();

        var topLocations = await db.BirdSightings
            .Where(s => s.UserId == userId)
            .GroupBy(s => s.Location)
            .Select(g => new
            {
                Location = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .Take(topCount)
            .Select(x => x.Location)
            .ToListAsync();

        Trace.WriteLine($"[BirdSightingService] Found {topLocations.Count} top locations");
        return topLocations;
    }

    public async Task<int> GetTotalBirdsSeenAsync(int userId)
    {
        Trace.WriteLine($"[BirdSightingService] Counting total birds seen by user {userId}");

        using var db = new BirdDbContext();

        var totalCount = await db.BirdSightings
            .Where(s => s.UserId == userId)
            .SumAsync(s => s.Count);

        Trace.WriteLine($"[BirdSightingService] Total birds seen: {totalCount}");
        return totalCount;
    }

    public async Task<int> GetUniqueSpeciesCountAsync(int userId)
    {
        Trace.WriteLine($"[BirdSightingService] Counting unique species for user {userId}");

        using var db = new BirdDbContext();

        var uniqueCount = await db.BirdSightings
            .Where(s => s.UserId == userId)
            .Select(s => s.BirdId)
            .Distinct()
            .CountAsync();

        Trace.WriteLine($"[BirdSightingService] Unique species: {uniqueCount}");
        return uniqueCount;
    }

    public async Task DeleteSightingAsync(int id, int userId)
    {
        Trace.WriteLine($"[BirdSightingService] Deleting sighting ID: {id}");

        using var db = new BirdDbContext();

        var sighting = await db.BirdSightings
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (sighting == null)
        {
            Trace.WriteLine($"[BirdSightingService] Sighting not found or unauthorized: {id}");
            throw new Exception("Sighting not found or you don't have permission to delete it");
        }

        db.BirdSightings.Remove(sighting);
        await db.SaveChangesAsync();

        Trace.WriteLine($"[BirdSightingService] Sighting deleted: {id}");
        Console.WriteLine($"Sighting deleted");
    }

    public async Task<BirdSighting?> GetSightingByIdAsync(int id)
    {
        Trace.WriteLine($"[BirdSightingService] Getting sighting ID: {id}");

        using var db = new BirdDbContext();

        var sighting = await db.BirdSightings
            .Include(s => s.Bird)
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sighting != null)
        {
            Trace.WriteLine($"[BirdSightingService] Found sighting at {sighting.Location}");
        }

        return sighting;
    }
}