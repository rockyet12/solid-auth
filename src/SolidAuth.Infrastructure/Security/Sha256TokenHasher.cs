using System.Security.Cryptography;
using System.Text;
using SolidAuth.Application.Abstractions;

namespace SolidAuth.Infrastructure.Security;

/// <summary>
/// Hash SHA-256 de tokens opacos. No necesita salt ni coste alto: el token
/// ya es 256 bits aleatorios, así que su hash no es adivinable.
/// </summary>
public sealed class Sha256TokenHasher : ITokenHasher
{
    public string Hash(string token) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
