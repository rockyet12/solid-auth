namespace SolidAuth.Domain.Users;

/// <summary>
/// Value Object que representa un email válido y normalizado.
///
/// Un email inválido no puede existir: si la instancia existe, el valor
/// es correcto. Por eso el constructor es privado y la única forma de
/// crear uno es <see cref="Create"/>, que valida y normaliza.
/// </summary>
public sealed record Email
{
    private const int MaxLength = 254;

    private Email(string value) => Value = value;

    /// <summary>Valor normalizado: minúsculas y sin espacios.</summary>
    public string Value { get; }

    /// <summary>
    /// Valida el formato y devuelve el email normalizado.
    /// </summary>
    /// <exception cref="InvalidEmailException">Si el formato no es válido.</exception>
    public static Email Create(string? raw)
    {
        var normalized = raw?.Trim().ToLowerInvariant() ?? string.Empty;

        if (!IsValid(normalized))
        {
            throw new InvalidEmailException(raw ?? string.Empty);
        }

        return new Email(normalized);
    }

    public override string ToString() => Value;

    private static bool IsValid(string value)
    {
        if (value.Length is 0 or > MaxLength)
        {
            return false;
        }

        var at = value.IndexOf('@');
        if (at <= 0 || at != value.LastIndexOf('@') || at == value.Length - 1)
        {
            return false;
        }

        var local = value[..at];
        var domain = value[(at + 1)..];

        if (local.Contains(' ') || domain.Contains(' ') || !domain.Contains('.'))
        {
            return false;
        }

        return !domain.StartsWith('.') && !domain.EndsWith('.');
    }
}
