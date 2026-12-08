namespace SolidAuth.Application.Auth;

/// <summary>
/// Configuración del caso de uso. Se valida al arrancar para que un valor
/// inválido (por ejemplo, un refresh token de 0 minutos) falle temprano.
/// </summary>
public sealed class AuthSettings
{
    /// <summary>Vida útil del refresh token.</summary>
    public TimeSpan RefreshTokenLifetime { get; init; } = TimeSpan.FromDays(7);
}
