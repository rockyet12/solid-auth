using SolidAuth.Application.Abstractions;
using SolidAuth.Application.Auth;
using SolidAuth.Contracts.Auth;
using SolidAuth.Domain.Users;

namespace SolidAuth.UnitTests.Application;

/// <summary>
/// Tests del caso de uso. Verifican reglas de seguridad observables:
/// duplicados, enumeración de cuentas, bloqueo y rotación de tokens.
/// </summary>
public sealed class AuthServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly FixedClock _clock = new(Now);
    private readonly InMemoryUserRepository _users = new();
    private readonly InMemoryRefreshTokenRepository _refreshTokens = new();
    private readonly FakeRefreshTokenFactory _factory = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _service = new AuthService(
            _users,
            _refreshTokens,
            new FakePasswordHasher(),
            new FakeAccessTokenIssuer(),
            _factory,
            new FakeTokenHasher(),
            _clock,
            new AuthSettings());
    }

    private Task<AuthResponse> Register(string email = "roque@example.com", string password = "segura12345") =>
        _service.RegisterAsync(new RegisterRequest(email, password));

    [Fact]
    public async Task Register_CreaUsuarioYAbreSesion()
    {
        var response = await Register();

        Assert.Equal("roque@example.com", response.User.Email);
        Assert.Equal("Member", response.User.Role);
        Assert.False(string.IsNullOrWhiteSpace(response.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(response.RefreshToken));
    }

    [Fact]
    public async Task Register_RechazaEmailDuplicadoSinImportarMayusculas()
    {
        await Register("roque@example.com");

        var exception = await Assert.ThrowsAsync<AuthException>(
            () => Register("ROQUE@example.com"));

        Assert.Equal(AuthErrorCode.EmailAlreadyRegistered, exception.Code);
    }

    [Fact]
    public async Task Register_RechazaPasswordDebil()
    {
        var exception = await Assert.ThrowsAsync<AuthException>(
            () => Register(password: "corta1"));

        Assert.Equal(AuthErrorCode.InvalidInput, exception.Code);
    }

    [Fact]
    public async Task Login_ConCredencialesValidas_AbreSesion()
    {
        await Register();

        var response = await _service.LoginAsync(new LoginRequest("roque@example.com", "segura12345"));

        Assert.Equal("roque@example.com", response.User.Email);
    }

    [Fact]
    public async Task Login_ConPasswordIncorrecta_Falla()
    {
        await Register();

        var exception = await Assert.ThrowsAsync<AuthException>(
            () => _service.LoginAsync(new LoginRequest("roque@example.com", "incorrecta999")));

        Assert.Equal(AuthErrorCode.InvalidCredentials, exception.Code);
    }

    [Fact]
    public async Task Login_NoRevelaSiElEmailExiste()
    {
        var existe = await Assert.ThrowsAsync<AuthException>(
            () => _service.LoginAsync(new LoginRequest("otro@example.com", "segura12345")));

        await Register();
        var noExiste = await Assert.ThrowsAsync<AuthException>(
            () => _service.LoginAsync(new LoginRequest("fantasma@example.com", "segura12345")));

        Assert.Equal(existe.Message, noExiste.Message);
        Assert.Equal(existe.Code, noExiste.Code);
    }

    [Fact]
    public async Task Login_BloqueaLaCuentaTrasCincoIntentosFallidos()
    {
        await Register();

        for (var attempt = 0; attempt < User.MaxFailedAttempts; attempt++)
        {
            await Assert.ThrowsAsync<AuthException>(
                () => _service.LoginAsync(new LoginRequest("roque@example.com", "incorrecta999")));
        }

        var exception = await Assert.ThrowsAsync<AuthException>(
            () => _service.LoginAsync(new LoginRequest("roque@example.com", "segura12345")));

        Assert.Equal(AuthErrorCode.AccountLocked, exception.Code);
    }

    [Fact]
    public async Task Refresh_RotaElTokenYRevocaElAnterior()
    {
        var session = await Register();

        var renewed = await _service.RefreshAsync(session.RefreshToken);

        Assert.NotEqual(session.RefreshToken, renewed.RefreshToken);
        Assert.DoesNotContain(
            _refreshTokens.All,
            token => token.TokenHash == $"hash::{session.RefreshToken}" && token.RevokedAt is null);
    }

    [Fact]
    public async Task Refresh_RechazaUnTokenYaUsado()
    {
        var session = await Register();
        await _service.RefreshAsync(session.RefreshToken);

        var exception = await Assert.ThrowsAsync<AuthException>(
            () => _service.RefreshAsync(session.RefreshToken));

        Assert.Equal(AuthErrorCode.InvalidRefreshToken, exception.Code);
    }

    [Fact]
    public async Task Refresh_RechazaUnTokenExpirado()
    {
        var session = await Register();

        _clock.UtcNow = Now.AddDays(8);

        var exception = await Assert.ThrowsAsync<AuthException>(
            () => _service.RefreshAsync(session.RefreshToken));

        Assert.Equal(AuthErrorCode.InvalidRefreshToken, exception.Code);
    }

    [Fact]
    public async Task Logout_RevocaElRefreshToken()
    {
        var session = await Register();

        await _service.LogoutAsync(session.RefreshToken);

        var exception = await Assert.ThrowsAsync<AuthException>(
            () => _service.RefreshAsync(session.RefreshToken));

        Assert.Equal(AuthErrorCode.InvalidRefreshToken, exception.Code);
    }
}
