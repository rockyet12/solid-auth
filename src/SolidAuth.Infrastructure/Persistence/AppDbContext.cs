using Microsoft.EntityFrameworkCore;
using SolidAuth.Domain.Sessions;
using SolidAuth.Domain.Users;

namespace SolidAuth.Infrastructure.Persistence;

/// <summary>
/// DbContext de EF Core. Mapea el dominio a tablas y centraliza la
/// configuración de columnas y restricciones. Ninguna capa superior
/// conoce este tipo: solo lo usan las implementaciones de repositorio.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
