namespace SolidAuth.Application.Abstractions;

/// <summary>
/// Genera refresh tokens opacos. Devuelve el token en claro (va al cliente)
/// y su hash (va a la base de datos), así nunca persistimos el original.
/// </summary>
public interface IRefreshTokenFactory
{
    IssuedRefreshToken Create();
}

/// <summary>Refresh token recién generado: original y hash.</summary>
public sealed record IssuedRefreshToken(string PlainText, string Hash);
