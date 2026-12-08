namespace SolidAuth.Contracts.Auth;

/// <summary>Datos que envía el cliente para registrarse.</summary>
public sealed record RegisterRequest(string Email, string Password);

/// <summary>Datos que envía el cliente para iniciar sesión.</summary>
public sealed record LoginRequest(string Email, string Password);

/// <summary>Cuerpo para renovar una sesión a partir del refresh token.</summary>
public sealed record RefreshRequest(string RefreshToken);

/// <summary>Cuerpo para cerrar sesión y revocar el refresh token.</summary>
public sealed record LogoutRequest(string RefreshToken);
