namespace SolidAuth.Domain.Sessions;

/// <summary>
/// Refresh token persistido. Solo guardamos su hash: si la base se filtra,
/// los tokens en claro no son utilizables.
/// </summary>
public sealed class RefreshToken
{
    private RefreshToken()
    {
    }

    private RefreshToken(
        Guid id,
        Guid userId,
        string tokenHash,
        DateTimeOffset createdAt,
        DateTimeOffset expiresAt)
    {
        Id = id;
        UserId = userId;
        TokenHash = tokenHash;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string TokenHash { get; private set; } = null!;

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    /// <summary>Fecha de revocación; null mientras siga vigente.</summary>
    public DateTimeOffset? RevokedAt { get; private set; }

    public static RefreshToken Issue(
        Guid userId,
        string tokenHash,
        DateTimeOffset now,
        TimeSpan lifetime)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(lifetime, TimeSpan.Zero);

        return new RefreshToken(
            Guid.CreateVersion7(now),
            userId,
            tokenHash,
            now,
            now.Add(lifetime));
    }

    public bool IsActive(DateTimeOffset now) =>
        RevokedAt is null && ExpiresAt > now;

    /// <summary>Revocación idempotente: la primera fecha se conserva.</summary>
    public void Revoke(DateTimeOffset now) => RevokedAt ??= now;
}
