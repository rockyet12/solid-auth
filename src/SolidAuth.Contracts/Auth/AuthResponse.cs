namespace SolidAuth.Contracts.Auth;

/// <summary>
/// Respuesta de autenticación: tokens y perfil del usuario.
/// El refresh token viaja en el cuerpo (no en la URL ni en logs).
/// </summary>
public sealed record AuthResponse(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt,
    UserResponse User);
