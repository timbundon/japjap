using App.Data;
using App.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace App.Services;

public class AuthService(AppDbContext db) {
    private string GenerateToken() {
        byte[] randomBytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(randomBytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }
    private string Hash(string input) {
        byte[] tokenBytes = Encoding.UTF8.GetBytes(input);
        byte[] hashBytes = SHA256.HashData(tokenBytes);
        return Convert.ToHexStringLower(hashBytes);
    }
    public async Task<User?> Register(string pseudonym, string password) {
        bool taken = await db.Users.AnyAsync(user => user.Pseudonym == pseudonym);
        if (taken) return null;
        string password_hash = Hash(password);
        User user = new User {Pseudonym = pseudonym, PasswordHash = password_hash};
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }
    public async Task<string?> Login(string pseudonym, string password) {
        string password_hash = Hash(password);
        User? user = await db.Users.FirstOrDefaultAsync(us => us.Pseudonym == pseudonym && us.PasswordHash == password_hash);
        if (user is null) return null;
        string raw_token = GenerateToken();
        string token_hash = Hash(raw_token);
        Session session = new Session {UserId = user.Id, TokenHash = token_hash, ExpiresAt = DateTimeOffset.UtcNow.AddDays(30)};
        db.Sessions.Add(session);
        await db.SaveChangesAsync();
        return raw_token;
    }
    public async Task<int?> TokenToUserId(string raw_token) {
        string token_hash = Hash(raw_token);
        Session? session = await db.Sessions.FirstOrDefaultAsync(s => s.TokenHash == token_hash);
        if (session is null) return null;
        return session.UserId;
    }
};