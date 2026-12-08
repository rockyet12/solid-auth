namespace SolidAuth.Application.Abstractions;

/// <summary>
/// Hashea tokens opacos (refresh tokens) antes de persistirlos.
/// Separado de <see cref="IPasswordHasher"/> porque la necesidad es distinta:
/// los tokens son aleatorios de alta entropía y se verifican por igualdad,
/// mientras una contraseña necesita un hash lento y con salt (BCrypt).
/// </summary>
public interface ITokenHasher
{
    string Hash(string token);
}
