namespace SolidAuth.Domain.Users;

/// <summary>
/// Password en claro, validado contra la política mínima.
///
/// Igual que <see cref="Email"/>, si la instancia existe es porque cumple
/// la política. Se mantiene separado del hash para que el dominio nunca
/// dependa de un algoritmo concreto (BCrypt, Argon2, etc.).
/// </summary>
public sealed record Password
{
    public const int MinLength = 10;
    public const int MaxLength = 128;

    private Password(string value) => Value = value;

    /// <summary>Valor en claro. Nunca se registra en logs: <see cref="ToString"/> lo oculta.</summary>
    public string Value { get; }

    /// <exception cref="WeakPasswordException">Si no cumple la política.</exception>
    public static Password Create(string? raw)
    {
        var value = raw ?? string.Empty;

        if (value.Length < MinLength)
        {
            throw new WeakPasswordException($"debe tener al menos {MinLength} caracteres");
        }

        if (value.Length > MaxLength)
        {
            throw new WeakPasswordException($"no puede superar los {MaxLength} caracteres");
        }

        if (!value.Any(char.IsLetter))
        {
            throw new WeakPasswordException("debe incluir al menos una letra");
        }

        if (!value.Any(char.IsDigit))
        {
            throw new WeakPasswordException("debe incluir al menos un número");
        }

        return new Password(value);
    }

    public override string ToString() => "********";
}
