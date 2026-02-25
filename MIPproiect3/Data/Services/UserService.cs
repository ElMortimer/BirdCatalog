using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using BirdCatalog.Data.Entities;

namespace BirdCatalog.Data.Services;

public class UserService
{
    public async Task<List<User>> GetAllUsersAsync()
    {
        using var db = new BirdDbContext();
        return await db.Users.OrderBy(u => u.Username).ToListAsync();
    }

    public async Task DeleteUserAsync(int id)
    {
        using var db = new BirdDbContext();
        var user = await db.Users.FindAsync(id);
        if (user != null)
        {
            db.Users.Remove(user);
            await db.SaveChangesAsync();
        }
    }
    public async Task<User?> AuthenticateAsync(string username, string password)
    {
        using var db = new BirdDbContext();

        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == username && u.IsActive);
        if (user == null)
            return null;

        var hash = ComputeHash(password, user.PasswordSalt);
        return hash == user.PasswordHash ? user : null;
    }

    public async Task CreateUserAsync(string username, string password, string fullName, string role)
    {
        using var db = new BirdDbContext();

        if (await db.Users.AnyAsync(u => u.Username == username))
            throw new Exception("Username already exists");

        var salt = GenerateSalt();
        var hash = ComputeHash(password, salt);

        var user = new User
        {
            Username = username,
            PasswordSalt = salt,
            PasswordHash = hash,
            FullName = fullName,
            Role = role,
            IsActive = true
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();
    }

    public async Task UpdateUserAsync(User user, string? newPassword)
    {
        using var db = new BirdDbContext();

        var dbUser = await db.Users.FindAsync(user.Id);
        if (dbUser == null)
            throw new Exception("User not found");

        dbUser.Username = user.Username;
        dbUser.FullName = user.FullName;
        dbUser.Role = user.Role;
        dbUser.IsActive = user.IsActive;

        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            var salt = GenerateSalt();
            var hash = ComputeHash(newPassword, salt);

            dbUser.PasswordSalt = salt;
            dbUser.PasswordHash = hash;
        }

        await db.SaveChangesAsync();
    }

    private string GenerateSalt()
    {
        var bytes = RandomNumberGenerator.GetBytes(16);
        return Convert.ToBase64String(bytes);
    }

    private string ComputeHash(string password, string salt)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password + salt);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}