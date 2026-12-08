using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SolidAuth.Application.Abstractions;
using SolidAuth.Domain.Users;

namespace SolidAuth.Infrastructure.Security;

/// <summary>
/// Opciones del emisor de JWT. Se enlazan desde configuración y se validan
/// al arrancar (<see cref="JwtOptions.Validate"/>).
/// </summary>
public sealed class JwtOptions
{
    public string Issuer { get; init; } = "SolidAuth";
    public string Audience { get; init; } = "SolidAuth.Client";
    public string SigningKey { get; init; } = string.Empty;
    public TimeSpan AccessTokenLifetime { get; init; } = TimeSpan.FromMinutes(15);

    /// <summary>Lanza si la configuración es insegura o incompleta.</summary>
    public void Validate()
    {
        if (Encoding.UTF8.GetByteCount(SigningKey) < 32)
        {
            throw new InvalidOperationException(
                "Jwt:SigningKey debe tener al menos 32 bytes (256 bits) para HS256.");
        }

        if (AccessTokenLifetime <= TimeSpan.Zero || AccessTokenLifetime > TimeSpan.FromHours(1))
        {
            throw new InvalidOperationException(
                "Jwt:AccessTokenLifetime debe estar entre 1 minuto y 1 hora.");
        }
    }
}
