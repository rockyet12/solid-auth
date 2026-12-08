namespace SolidAuth.Application.Abstractions;

/// <summary>
/// Puerto para hashear contraseñas. El dominio exige «un hash», pero no
/// sabe si es BCrypt, Argon2 o PBKDF2: eso lo decide la infraestructura.
/// </summary>
public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string passwordHash);
}
