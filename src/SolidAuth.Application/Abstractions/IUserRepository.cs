using SolidAuth.Domain.Users;

namespace SolidAuth.Application.Abstractions;

/// <summary>
/// Puerto de salida para persistir usuarios. La aplicación define QUÉ
/// necesita; la infraestructura decide CÓMO (EF Core, en este caso).
/// Es la «D» de SOLID: Dependency Inversion.
/// </summary>
public interface IUserRepository
{
    Task<User?> FindByEmailAsync(Email email, CancellationToken cancellationToken = default);

    Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(User user, CancellationToken cancellationToken = default);

    Task UpdateAsync(User user, CancellationToken cancellationToken = default);
}
