using SolidAuth.Application.Auth;

namespace SolidAuth.Api.Endpoints;

/// <summary>
/// Mapeo de errores de aplicación a respuestas HTTP. Centralizar esto
/// mantiene los endpoints enfocados en el flujo feliz y da al cliente
/// códigos estables que puede interpretar.
/// </summary>
internal static class AuthErrorMapper
{
    public static IResult ToProblem(this AuthException exception)
    {
        var (status, code) = exception.Code switch
        {
            AuthErrorCode.InvalidCredentials => (StatusCodes.Status401Unauthorized, "invalid_credentials"),
            AuthErrorCode.AccountLocked => (StatusCodes.Status423Locked, "account_locked"),
            AuthErrorCode.EmailAlreadyRegistered => (StatusCodes.Status409Conflict, "email_already_registered"),
            AuthErrorCode.InvalidRefreshToken => (StatusCodes.Status401Unauthorized, "invalid_refresh_token"),
            _ => (StatusCodes.Status400BadRequest, "invalid_input")
        };

        return Results.Problem(
            statusCode: status,
            title: code,
            detail: exception.Message);
    }
}
