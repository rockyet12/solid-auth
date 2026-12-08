using SolidAuth.Application.Abstractions;
using SolidAuth.Contracts.Auth;
using SolidAuth.Domain;
using SolidAuth.Domain.Sessions;
using SolidAuth.Domain.Users;

namespace SolidAuth.Application.Auth;

/// <summary>
/// Caso de uso central de autenticación.
///
/// Responsabilidad única (S de SOLID): orquestar registro, login, refresh y
/// logout. No sabe de HTTP, ni de EF Core, ni de BCrypt: colabora con los
/// puertos (<see cref="IUserRepository"/>, <see cref="IPasswordHasher"/>, …)
/// que la infraestructura implementa. Esto también la hace testeable con
/// dobles en memoria.
/// </summary>
public sealed class AuthService(
    IUserRepository users,
    IRefreshTokenRepository refreshTokens,
    IPasswordHasher passwordHasher,
    IAccessTokenIssuer accessTokens,
    IRefreshTokenFactory refreshTokenFactory,
    ITokenHasher tokenHasher,
    IClock clock,
    AuthSettings settings)
{
    /// <summary>
    /// Hash de relleno para igualar el tiempo de respuesta cuando el email
    /// no existe y evitar enumeración de cuentas por timing.
    /// </summary>
    private const string DummyPasswordHash =
        "$2a$12$R9h/cIPz0gi.URNNX3kh2OPST9/PgBkqquzi.Ss7KIUgO2t0jWMUW";

    /// <summary>
    /// Registra un usuario. Valida email y contraseña en el dominio y
    /// rechaza duplicados por email normalizado.
    /// </summary>
    public async Task<AuthResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = ParseEmail(request.Email);
        var password = ParsePassword(request.Password);

        if (await users.FindByEmailAsync(email, cancellationToken) is not null)
        {
            throw new AuthException(
                AuthErrorCode.EmailAlreadyRegistered,
                "Ya existe una cuenta con ese email.");
        }

        var user = User.Register(email, passwordHasher.Hash(password.Value), clock.UtcNow);

        await users.AddAsync(user, cancellationToken);
        return await StartSessionAsync(user, cancellationToken);
    }

    /// <summary>
    /// Valida credenciales con mensajes genéricos (no revela si el email
    /// existe), aplica bloqueo por intentos fallidos y abre sesión.
    /// </summary>
    public async Task<AuthResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = ParseEmail(request.Email);
        var password = request.Password ?? string.Empty;
        var user = await users.FindByEmailAsync(email, cancellationToken);

        if (user is null)
        {
            // Verificamos contra un hash de relleno para que el tiempo de
            // respuesta no delate que el email no está registrado.
            passwordHasher.Verify(password, DummyPasswordHash);
            throw InvalidCredentials();
        }

        if (user.IsLockedOut(clock.UtcNow))
        {
            throw new AuthException(
                AuthErrorCode.AccountLocked,
                "La cuenta está bloqueada temporalmente. Intentá más tarde.");
        }

        if (!passwordHasher.Verify(password, user.PasswordHash))
        {
            user.RegisterFailedLogin(clock.UtcNow);
            await users.UpdateAsync(user, cancellationToken);
            throw InvalidCredentials();
        }

        user.RegisterSuccessfulLogin();
        await users.UpdateAsync(user, cancellationToken);

        return await StartSessionAsync(user, cancellationToken);
    }

    /// <summary>
    /// Rota el refresh token: revoca el usado y emite uno nuevo.
    /// Si el token no existe o está inactivo, rechaza.
    /// </summary>
    public async Task<AuthResponse> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            throw InvalidRefreshToken();
        }

        var now = clock.UtcNow;
        var stored = await refreshTokens.FindByHashAsync(tokenHasher.Hash(refreshToken), cancellationToken);

        if (stored is null || !stored.IsActive(now))
        {
            throw InvalidRefreshToken();
        }

        var user = await users.FindByIdAsync(stored.UserId, cancellationToken)
            ?? throw InvalidRefreshToken();

        stored.Revoke(now);
        await refreshTokens.UpdateAsync(stored, cancellationToken);

        return await StartSessionAsync(user, cancellationToken);
    }

    /// <summary>Cierra la sesión revocando el refresh token recibido.</summary>
    public async Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return;
        }

        var stored = await refreshTokens.FindByHashAsync(tokenHasher.Hash(refreshToken), cancellationToken);

        if (stored is null || !stored.IsActive(clock.UtcNow))
        {
            return;
        }

        stored.Revoke(clock.UtcNow);
        await refreshTokens.UpdateAsync(stored, cancellationToken);
    }

    private async Task<AuthResponse> StartSessionAsync(User user, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;

        var access = accessTokens.Issue(user);
        var refresh = refreshTokenFactory.Create();

        var token = RefreshToken.Issue(user.Id, refresh.Hash, now, settings.RefreshTokenLifetime);
        await refreshTokens.AddAsync(token, cancellationToken);

        return new AuthResponse(
            access.Token,
            access.ExpiresAt,
            refresh.PlainText,
            token.ExpiresAt,
            new UserResponse(user.Id, user.Email.Value, user.Role.ToString(), user.CreatedAt));
    }

    private static Email ParseEmail(string? raw)
    {
        try
        {
            return Email.Create(raw);
        }
        catch (DomainException exception)
        {
            throw new AuthException(AuthErrorCode.InvalidInput, exception.Message);
        }
    }

    private static Password ParsePassword(string? raw)
    {
        try
        {
            return Password.Create(raw);
        }
        catch (DomainException exception)
        {
            throw new AuthException(AuthErrorCode.InvalidInput, exception.Message);
        }
    }

    private static AuthException InvalidCredentials() =>
        new(AuthErrorCode.InvalidCredentials, "Email o contraseña incorrectos.");

    private static AuthException InvalidRefreshToken() =>
        new(AuthErrorCode.InvalidRefreshToken, "Refresh token inválido o expirado.");
}
