namespace SolidAuth.Domain.Users;

/// <summary>
/// Excepción de dominio: la contraseña no cumple la política mínima.
/// </summary>
public sealed class WeakPasswordException(string reason)
    : DomainException($"La contraseña no es válida: {reason}.");
