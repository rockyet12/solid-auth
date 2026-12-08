using SolidAuth.Domain.Users;

namespace SolidAuth.Application.Abstractions;

/// <summary>Puerto que emite el access token (JWT) de un usuario autenticado.</summary>
public interface IAccessTokenIssuer
{
    IssuedAccessToken Issue(User user);
}

/// <summary>Resultado de emitir un access token.</summary>
public sealed record IssuedAccessToken(string Token, DateTimeOffset ExpiresAt);
