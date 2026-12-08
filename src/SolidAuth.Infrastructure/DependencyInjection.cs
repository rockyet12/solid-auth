using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SolidAuth.Application.Abstractions;
using SolidAuth.Application.Auth;
using SolidAuth.Infrastructure.Persistence;
using SolidAuth.Infrastructure.Security;

namespace SolidAuth.Infrastructure;

/// <summary>
/// Composición de la infraestructura: cada interfaz (puerto) se enlaza
/// con su implementación concreta. Toda la configuración del «cómo» queda
/// acá, y la API solo llama a <see cref="AddInfrastructure"/>.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? "Data Source=solidauth.db";

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        var jwtOptions = configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
        jwtOptions.Validate();
        services.AddSingleton(jwtOptions);

        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<IUserRepository, EfUserRepository>();
        services.AddScoped<IRefreshTokenRepository, EfRefreshTokenRepository>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<ITokenHasher, Sha256TokenHasher>();
        services.AddSingleton<IRefreshTokenFactory, SecureRefreshTokenFactory>();
        services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();

        var authSettings = new AuthSettings
        {
            RefreshTokenLifetime = TimeSpan.FromDays(
                configuration.GetValue("Auth:RefreshTokenDays", 7))
        };
        services.AddSingleton(authSettings);

        services.AddScoped<AuthService>();

        return services;
    }
}
