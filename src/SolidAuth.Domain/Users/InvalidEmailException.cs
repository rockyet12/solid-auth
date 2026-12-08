namespace SolidAuth.Domain.Users;

/// <summary>
/// Excepción de dominio: el email recibido no tiene un formato válido.
/// Vive en el dominio para que la regla de negocio no dependa de
/// ningún framework de validación HTTP.
/// </summary>
public sealed class InvalidEmailException(string value)
    : DomainException($"'{value}' no es un email válido.")
{
}
