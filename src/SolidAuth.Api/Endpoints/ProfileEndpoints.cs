using System.Security.Claims;

namespace SolidAuth.Api.Endpoints;

/// <summary>
/// Endpoint protegido de ejemplo. Sirve para comprobar que el JWT emitido
/// es aceptado y que los claims (email, rol) llegan correctamente.
/// </summary>
internal static class ProfileEndpoints
{
    public static IEndpointRouteBuilder MapProfileEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/profile", (ClaimsPrincipal user) => Results.Ok(new
        {
            id = user.FindFirstValue("sub"),
            email = user.FindFirstValue("email"),
            role = user.FindFirstValue("role")
        }))
        .RequireAuthorization()
        .WithTags("Profile")
        .WithName("GetProfile")
        .WithSummary("Devuelve el perfil del usuario autenticado")
        .Produces(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        return app;
    }
}
