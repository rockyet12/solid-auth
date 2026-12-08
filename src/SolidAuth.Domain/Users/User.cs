namespace SolidAuth.Domain.Users;

/// <summary>
/// Usuario: raíz del agregado. Toda modificación pasa por sus métodos,
/// de modo que las reglas (bloqueo por intentos fallidos, rol) no puedan
/// quedar en un estado inconsistente desde afuera.
/// </summary>
public sealed class User
{
    /// <summary>Intentos fallidos antes de bloquear la cuenta.</summary>
    public const int MaxFailedAttempts = 5;

    /// <summary>Duración del bloqueo automático.</summary>
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    /// <summary>Constructor sin parámetros requerido por EF Core.</summary>
    private User()
    {
    }

    private User(Guid id, Email email, string passwordHash, UserRole role, DateTimeOffset createdAt)
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }

    public Email Email { get; private set; } = null!;

    /// <summary>Solo se guarda el hash; la contraseña en claro jamás se persiste.</summary>
    public string PasswordHash { get; private set; } = null!;

    public UserRole Role { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public int FailedLoginAttempts { get; private set; }

    public DateTimeOffset? LockedUntil { get; private set; }

    /// <summary>
    /// Crea un usuario nuevo. El hash lo produce un puerto de aplicación,
    /// así el dominio no conoce el algoritmo de hashing.
    /// </summary>
    public static User Register(
        Email email,
        string passwordHash,
        DateTimeOffset now,
        UserRole role = UserRole.Member)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        return new User(Guid.CreateVersion7(now), email, passwordHash, role, now);
    }

    public bool IsLockedOut(DateTimeOffset now) =>
        LockedUntil is { } until && until > now;

    /// <summary>
    /// Suma un intento fallido; al llegar al máximo bloquea la cuenta
    /// por <see cref="LockoutDuration"/> y reinicia el contador.
    /// </summary>
    public void RegisterFailedLogin(DateTimeOffset now)
    {
        FailedLoginAttempts++;

        if (FailedLoginAttempts >= MaxFailedAttempts)
        {
            LockedUntil = now.Add(LockoutDuration);
            FailedLoginAttempts = 0;
        }
    }

    public void RegisterSuccessfulLogin()
    {
        FailedLoginAttempts = 0;
        LockedUntil = null;
    }
}
