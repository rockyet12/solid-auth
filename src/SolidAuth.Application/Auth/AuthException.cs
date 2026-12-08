namespace SolidAuth.Application.Auth;

/// <summary>
/// Códigos de error estables de autenticación. La API los mapea a HTTP
/// y el cliente puede reaccionar sin depender del texto del mensaje.
/// </summary>
public enum AuthErrorCode
{
    InvalidCredentials,
    AccountLocked,
    EmailAlreadyRegistered,
    InvalidRefreshToken,
    InvalidInput
}

/// <summary>
/// Error controlado de autenticación. Se lanza para casos esperables
/// (credenciales malas, email repetido) y la API lo convierte en respuesta.
/// </summary>
public sealed class AuthException(AuthErrorCode code, string message) : Exception(message)
{
    public AuthErrorCode Code { get; } = code;
}
