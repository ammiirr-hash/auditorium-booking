
using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Auth;

public class UserPasswordInitializer
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _configuration;

    public UserPasswordInitializer(
        AppDbContext context,
        PasswordHasher<User> passwordHasher,
        IConfiguration configuration)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task InitializeAsync()
    {
        var users = await _context.Users.ToListAsync();

        foreach (var user in users)
        {
            var password = _configuration[$"InitialPasswords:{user.Email}"];

            if (string.IsNullOrWhiteSpace(password))
                continue;

            if (!string.IsNullOrWhiteSpace(user.PasswordHash))
                continue;

            user.PasswordHash = _passwordHasher.HashPassword(user, password);
        }

        await _context.SaveChangesAsync();
    }
}
