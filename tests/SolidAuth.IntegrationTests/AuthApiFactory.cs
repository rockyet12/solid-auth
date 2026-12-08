using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace SolidAuth.IntegrationTests;

/// <summary>
/// Fábrica de la API para tests. Usa una base SQLite en archivo temporal
/// (aislada por ejecución) y una clave JWT de test, sin tocar la base de
/// desarrollo ni las migraciones de la máquina.
/// </summary>
public sealed class AuthApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath =
        Path.Combine(Path.GetTempPath(), $"solidauth-tests-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = $"Data Source={_databasePath}",
                ["Jwt:SigningKey"] = "integration-test-signing-key-at-least-32-bytes!!",
                ["RateLimit:AuthPermitLimit"] = "1000"
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing)
        {
            return;
        }

        File.Delete(_databasePath);
    }
}
