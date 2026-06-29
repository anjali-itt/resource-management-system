using Microsoft.EntityFrameworkCore;
using PRM.Application.Abstractions.Security;
using PRM.Domain.Entities;
using PRM.Domain.Enums;
using PRM.Infrastructure.Persistence;

namespace PRM.Infrastructure.Seeding;

public sealed class DefaultAdminSeeder
{
    private const string DefaultUsername = "admin";
    private const string DefaultEmail = "admin@prm.local";
    private const string DefaultFullName = "Default Admin";
    private const string DefaultTemporaryPassword = "Admin@1234";

    private readonly AppDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;

    public DefaultAdminSeeder(AppDbContext dbContext, IPasswordHasher passwordHasher)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }

    public string SeededUsername => DefaultUsername;
    public string SeededTemporaryPassword => DefaultTemporaryPassword;

    public async Task<bool> SeedAsync(CancellationToken cancellationToken = default)
    {
        var anyAdminExists = await _dbContext.Users
            .AnyAsync(u => u.Role == UserRole.Admin, cancellationToken);

        if (anyAdminExists)
            return false;

        var now = DateTime.UtcNow;
        var admin = new User
        {
            FullName = DefaultFullName,
            Email = DefaultEmail,
            Username = DefaultUsername,
            PasswordHash = _passwordHasher.Hash(DefaultTemporaryPassword),
            Role = UserRole.Admin,
            IsActive = true,
            ForcePasswordChange = true,
            CreatedAt = now,
            UpdatedAt = now,
        };

        await _dbContext.Users.AddAsync(admin, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
