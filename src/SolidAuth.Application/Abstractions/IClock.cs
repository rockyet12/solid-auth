namespace SolidAuth.Application.Abstractions;

/// <summary>
/// Reloj inyectable. Evita usar <see cref="DateTimeOffset.UtcNow"/> directo,
/// lo que hace los tests de bloqueo/expiración deterministas.
/// </summary>
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
