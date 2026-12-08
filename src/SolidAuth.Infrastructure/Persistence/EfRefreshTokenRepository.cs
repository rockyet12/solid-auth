using Microsoft.EntityFrameworkCore;
using SolidAuth.Application.Abstractions;
using SolidAuth.Domain.Sessions;

namespace SolidAuth.Infrastructure.Persistence;

/// <summary>Implementación EF Core del puerto <see cref="IRefreshTokenRepository"/>.</summary>
public sealed class EfRefreshTokenRepository(AppDbContext db) : IRefreshTokenRepository
{
    public async Task AddAsync(RefreshToken token, CancellationToken cancellationToken = default)
    {
        db.RefreshTokens.Add(token);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<RefreshToken?> FindByHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default) =>
        db.RefreshTokens.SingleOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

    public async Task UpdateAsync(RefreshToken token, CancellationToken cancellationToken = default)
    {
        db.RefreshTokens.Update(token);
        await db.SaveChangesAsync(cancellationToken);
    }
}
