using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SolidAuth.Domain.Users;

namespace SolidAuth.Infrastructure.Persistence.Configurations;

/// <summary>
/// Mapeo de <see cref="User"/>. La configuración vive en infraestructura,
/// no en el dominio: así el modelo de negocio queda libre de EF Core.
/// </summary>
internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(user => user.Id);

        builder.Property(user => user.Id).ValueGeneratedNever();

        // Email es un value object: se guarda su valor con un converter.
        builder
            .Property(user => user.Email)
            .HasConversion(email => email.Value, value => Email.Create(value))
            .HasColumnName("email")
            .HasMaxLength(254)
            .IsRequired();

        builder.HasIndex(user => user.Email).IsUnique();

        builder
            .Property(user => user.PasswordHash)
            .HasColumnName("password_hash")
            .HasMaxLength(100)
            .IsRequired();

        builder
            .Property(user => user.Role)
            .HasConversion<string>()
            .HasColumnName("role")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(user => user.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(user => user.FailedLoginAttempts).HasColumnName("failed_login_attempts").IsRequired();
        builder.Property(user => user.LockedUntil).HasColumnName("locked_until");
    }
}
