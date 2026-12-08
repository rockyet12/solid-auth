using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SolidAuth.Contracts.Auth;

namespace SolidAuth.IntegrationTests;

/// <summary>
/// Tests HTTP end-to-end: registro, login, refresh, logout y acceso
/// al endpoint protegido con el JWT real emitido por la API.
/// </summary>
public sealed class AuthEndpointsTests : IClassFixture<AuthApiFactory>
{
    private readonly HttpClient _client;

    public AuthEndpointsTests(AuthApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static string UniqueEmail() => $"user-{Guid.NewGuid():N}@example.com";

    [Fact]
    public async Task Register_Devuelve201ConTokensYPerfil()
    {
        var email = UniqueEmail();

        var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(email, "segura12345"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(body);
        Assert.Equal(email, body!.User.Email);
        Assert.Equal("Member", body.User.Role);
        Assert.False(string.IsNullOrWhiteSpace(body.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(body.RefreshToken));
    }

    [Fact]
    public async Task Register_EmailDuplicado_Devuelve409()
    {
        var email = UniqueEmail();
        var request = new RegisterRequest(email, "segura12345");

        await _client.PostAsJsonAsync("/api/auth/register", request);
        var duplicate = await _client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [Fact]
    public async Task Register_PasswordDebil_Devuelve400()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(UniqueEmail(), "corta1"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_ConCredencialesValidas_Devuelve200()
    {
        var email = UniqueEmail();
        await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest(email, "segura12345"));

        var response = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest(email, "segura12345"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_ConPasswordIncorrecta_Devuelve401()
    {
        var email = UniqueEmail();
        await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest(email, "segura12345"));

        var response = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest(email, "incorrecta999"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_DevuelveNuevoParDeTokens()
    {
        var email = UniqueEmail();
        var registered = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(email, "segura12345"));
        var session = await registered.Content.ReadFromJsonAsync<AuthResponse>();

        var response = await _client.PostAsJsonAsync(
            "/api/auth/refresh",
            new RefreshRequest(session!.RefreshToken));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var renewed = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotEqual(session.RefreshToken, renewed!.RefreshToken);
    }

    [Fact]
    public async Task Profile_SinToken_Devuelve401()
    {
        var response = await _client.GetAsync("/api/profile");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Profile_ConTokenValido_DevuelveElUsuario()
    {
        var email = UniqueEmail();
        var registered = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(email, "segura12345"));
        var session = await registered.Content.ReadFromJsonAsync<AuthResponse>();

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/profile");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", session!.AccessToken);

        var response = await _client.SendAsync(request);
        var body = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(email, body!["email"]);
        Assert.Equal("Member", body["role"]);
    }

    [Fact]
    public async Task Logout_RevocaElRefreshToken()
    {
        var email = UniqueEmail();
        var registered = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(email, "segura12345"));
        var session = await registered.Content.ReadFromJsonAsync<AuthResponse>();

        var logout = await _client.PostAsJsonAsync(
            "/api/auth/logout",
            new LogoutRequest(session!.RefreshToken));

        var refresh = await _client.PostAsJsonAsync(
            "/api/auth/refresh",
            new RefreshRequest(session.RefreshToken));

        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, refresh.StatusCode);
    }
}
