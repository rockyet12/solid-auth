using SolidAuth.Application.Abstractions;
using SolidAuth.Domain.Sessions;
using SolidAuth.Domain.Users;

namespace SolidAuth.UnitTests.Application;

/// <summary>
/// Implementaciones en memoria de los puertos. Permiten testear el caso
/// de uso sin base de datos ni criptografía real (rápido y determinista).
/// </summary>
internal sealed class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<Guid, User> _users = [];

    public Task<User?> FindByEmailAsync(Email email, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.Values.SingleOrDefault(user => user.Email == email));

    public Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.GetValueOrDefault(id));

    public Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        _users[user.Id] = user;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        _users[user.Id] = user;
        return Task.CompletedTask;
    }
}

internal sealed class InMemoryRefreshTokenRepository : IRefreshTokenRepository
{
    private readonly Dictionary<string, RefreshToken> _tokens = [];

    public Task AddAsync(RefreshToken token, CancellationToken cancellationToken = default)
    {
        _tokens[token.TokenHash] = token;
        return Task.CompletedTask;
    }

    public Task<RefreshToken?> FindByHashAsync(string tokenHash, CancellationToken cancellationToken = default) =>
        Task.FromResult(_tokens.GetValueOrDefault(tokenHash));

    public Task UpdateAsync(RefreshToken token, CancellationToken cancellationToken = default)
    {
        _tokens[token.TokenHash] = token;
        return Task.CompletedTask;
    }

    public IReadOnlyCollection<RefreshToken> All => _tokens.Values;
}

/// <summary>Hash reversible solo para tests: el algoritmo no importa acá.</summary>
internal sealed class FakePasswordHasher : IPasswordHasher
{
    public string Hash(string password) => $"hashed::{password}";

    public bool Verify(string password, string passwordHash) => passwordHash == $"hashed::{password}";
}

internal sealed class FakeTokenHasher : ITokenHasher
{
    public string Hash(string token) => $"hash::{token}";
}

internal sealed class FakeRefreshTokenFactory : IRefreshTokenFactory
{
    private int _counter;

    public IssuedRefreshToken Create()
    {
        var plainText = $"refresh-{++_counter}";
        return new IssuedRefreshToken(plainText, $"hash::{plainText}");
    }
}

internal sealed class FakeAccessTokenIssuer : IAccessTokenIssuer
{
    public IssuedAccessToken Issue(User user) =>
        new($"access::{user.Id}", new DateTimeOffset(2026, 1, 1, 12, 15, 0, TimeSpan.Zero));
}

internal sealed class FixedClock(DateTimeOffset now) : IClock
{
    public DateTimeOffset UtcNow { get; set; } = now;
}
