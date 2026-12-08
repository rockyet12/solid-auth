namespace SolidAuth.Domain.Users;

/// <summary>
/// Roles disponibles en la aplicación. El rol se modela como un enum
/// porque el conjunto es cerrado: agregar roles nuevos es un cambio
/// deliberado y revisable, no un dato que llegue desde afuera.
/// </summary>
public enum UserRole
{
    Member = 0,
    Admin = 1
}
