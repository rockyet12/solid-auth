using SolidAuth.Application.Abstractions;

namespace SolidAuth.Infrastructure.Security;

/// <summary>
/// Hash de contraseñas con BCrypt. El coste (work factor) se sube con la
/// versión, no con la cantidad de datos: por defecto usamos el recomendado
/// (12), que equilibra resistencia a fuerza bruta y latencia aceptable.
/// </summary>
public sealed class BCryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;

    public string Hash(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public bool Verify(string password, string passwordHash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            // Un hash corrupto no debe romper el flujo ni filtrar información.
            return false;
        }
    }
}
