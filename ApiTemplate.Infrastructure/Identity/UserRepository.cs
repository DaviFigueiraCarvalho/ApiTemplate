using ApiTemplate.Application.Abstractions.Identity;
using ApiTemplate.Domain.Identity;
using ApiTemplate.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ApiTemplate.Infrastructure.Identity;

public sealed class UserRepository(AppDbContext context) : IUserRepository
{
    public Task<User?> GetByIdAsync(long id, CancellationToken cancellationToken = default) =>
        context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == id, cancellationToken);

    public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var normalizedUsername = username.Trim().ToLowerInvariant();
        return context.Users.FirstOrDefaultAsync(
            user => user.Username == normalizedUsername,
            cancellationToken);
    }

    public async Task<IReadOnlyList<User>> GetPageAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default) =>
        await context.Users
            .AsNoTracking()
            .OrderBy(user => user.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public Task<bool> UsernameExistsAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        var normalizedUsername = username.Trim().ToLowerInvariant();
        return context.Users.AnyAsync(
            user => user.Username == normalizedUsername,
            cancellationToken);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken = default) =>
        await context.Users.AddAsync(user, cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await context.SaveChangesAsync(cancellationToken);
}
