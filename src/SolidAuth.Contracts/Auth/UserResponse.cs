namespace SolidAuth.Contracts.Auth;

/// <summary>Perfil público del usuario. No expone hash ni intentos fallidos.</summary>
public sealed record UserResponse(
    Guid Id,
    string Email,
    string Role,
    DateTimeOffset CreatedAt);
