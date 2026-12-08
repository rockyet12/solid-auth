using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SolidAuth.Application.Abstractions;
using SolidAuth.Domain.Users;

namespace SolidAuth.Infrastructure.Security;

/// <summary>
/// Emite access tokens JWT firmados con HS256. Incluye solo los claims
/// necesarios (sub, email, rol) y una vida corta: el estado de sesión
/// real vive en el refresh token, no en el JWT.
/// </summary>
public sealed class JwtAccessTokenIssuer(JwtOptions options, IClock clock) : IAccessTokenIssuer
{
    public IssuedAccessToken Issue(User user)
    {
        var now = clock.UtcNow;
        var expiresAt = now.Add(options.AccessTokenLifetime);

        var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(options.SigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = options.Issuer,
            Audience = options.Audience,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expiresAt.UtcDateTime,
            SigningCredentials = credentials,
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = user.Id.ToString(),
                [JwtRegisteredClaimNames.Email] = user.Email.Value,
                ["role"] = user.Role.ToString()
            }
        };

        var handler = new JsonWebTokenHandler();
        return new IssuedAccessToken(handler.CreateToken(descriptor), expiresAt);
    }
}
