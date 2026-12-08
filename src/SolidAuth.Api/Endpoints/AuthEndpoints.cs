using SolidAuth.Application.Auth;
using SolidAuth.Contracts.Auth;

namespace SolidAuth.Api.Endpoints;

/// <summary>
/// Endpoints HTTP de autenticación. Son adaptadores finos: reciben el
/// request, delegan en el caso de uso y traducen el resultado. No contienen
/// reglas de negocio.
/// </summary>
internal static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth").RequireRateLimiting("auth");

        group.MapPost("/register", async (
            RegisterRequest request,
            AuthService auth,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var response = await auth.RegisterAsync(request, cancellationToken);
                return Results.Created($"/api/users/{response.User.Id}", response);
            }
            catch (AuthException exception)
            {
                return exception.ToProblem();
            }
        })
        .WithName("Register")
        .WithSummary("Crea una cuenta y abre sesión")
        .Produces<AuthResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPost("/login", async (
            LoginRequest request,
            AuthService auth,
            CancellationToken cancellationToken) =>
        {
            try
            {
                return Results.Ok(await auth.LoginAsync(request, cancellationToken));
            }
            catch (AuthException exception)
            {
                return exception.ToProblem();
            }
        })
        .WithName("Login")
        .WithSummary("Valida credenciales y abre sesión")
        .Produces<AuthResponse>()
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status423Locked);

        group.MapPost("/refresh", async (
            RefreshRequest request,
            AuthService auth,
            CancellationToken cancellationToken) =>
        {
            try
            {
                return Results.Ok(await auth.RefreshAsync(request.RefreshToken, cancellationToken));
            }
            catch (AuthException exception)
            {
                return exception.ToProblem();
            }
        })
        .WithName("Refresh")
        .WithSummary("Rota el refresh token y emite un nuevo access token")
        .Produces<AuthResponse>()
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapPost("/logout", async (
            LogoutRequest request,
            AuthService auth,
            CancellationToken cancellationToken) =>
        {
            await auth.LogoutAsync(request.RefreshToken, cancellationToken);
            return Results.NoContent();
        })
        .WithName("Logout")
        .WithSummary("Revoca el refresh token")
        .Produces(StatusCodes.Status204NoContent);

        return app;
    }
}
