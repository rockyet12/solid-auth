using SolidAuth.Domain.Sessions;

namespace SolidAuth.Application.Abstractions;

/// <summary>Puerto de salida para refrescar sesiones (tokens rotativos).</summary>
public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken token, CancellationToken cancellationToken = default);

    Task<RefreshToken?> FindByHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    Task UpdateAsync(RefreshToken token, CancellationToken cancellationToken = default);
}
