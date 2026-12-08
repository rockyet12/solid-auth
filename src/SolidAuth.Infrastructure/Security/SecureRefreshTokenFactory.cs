using System.Security.Cryptography;
using SolidAuth.Application.Abstractions;

namespace SolidAuth.Infrastructure.Security;

/// <summary>
/// Genera refresh tokens con <see cref="RandomNumberGenerator"/>: 32 bytes
/// (256 bits) en Base64Url. Devuelve el texto y su hash SHA-256.
/// </summary>
public sealed class SecureRefreshTokenFactory(ITokenHasher tokenHasher) : IRefreshTokenFactory
{
    public IssuedRefreshToken Create()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        var plainText = Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

        return new IssuedRefreshToken(plainText, tokenHasher.Hash(plainText));
    }
}
