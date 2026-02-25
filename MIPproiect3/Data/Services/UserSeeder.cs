using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using BirdCatalog.Data.Entities;

namespace BirdCatalog.Data.Services;

public static class UserSeeder
{
    public static async Task SeedAsync()
    {
        Debug.WriteLine("SEEDER STARTED");
        using var db = new BirdDbContext();

        if (db.Users.Any())
            return;

        var salt = GenerateSalt();
        var hash = ComputeHash("admin", salt);

        var admin = new User
        {
            Username = "admin",
            FullName = "Administrator",
            PasswordSalt = salt,
            PasswordHash = hash,
            Role = "Admin",
            IsActive = true
        };

        db.Users.Add(admin);
        await db.SaveChangesAsync();
    }

    private static string GenerateSalt()
    {
        var bytes = RandomNumberGenerator.GetBytes(16);
        return Convert.ToBase64String(bytes);
    }

    private static string ComputeHash(string password, string salt)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password + salt);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}