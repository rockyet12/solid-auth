using Microsoft.EntityFrameworkCore;
using SolidAuth.Application.Abstractions;
using SolidAuth.Domain.Users;

namespace SolidAuth.Infrastructure.Persistence;

/// <summary>Implementación EF Core del puerto <see cref="IUserRepository"/>.</summary>
public sealed class EfUserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> FindByEmailAsync(Email email, CancellationToken cancellationToken = default) =>
        db.Users.SingleOrDefaultAsync(user => user.Email == email, cancellationToken);

    public Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Users.SingleOrDefaultAsync(user => user.Id == id, cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        db.Users.Update(user);
        await db.SaveChangesAsync(cancellationToken);
    }
}
