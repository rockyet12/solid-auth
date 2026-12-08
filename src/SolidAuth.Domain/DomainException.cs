namespace SolidAuth.Domain;

/// <summary>
/// Base para los errores que representan una regla de negocio incumplida.
/// La capa de API los traduce a códigos HTTP; el dominio no sabe de HTTP.
/// </summary>
public abstract class DomainException(string message) : Exception(message);
