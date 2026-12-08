using SolidAuth.Domain.Users;

namespace SolidAuth.UnitTests.Domain;

/// <summary>
/// Tests de las reglas del agregado User: bloqueo por intentos fallidos
/// y reactivación al iniciar sesión correctamente.
/// </summary>
public sealed class UserTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private static User NewUser() =>
        User.Register(Email.Create("roque@example.com"), "hash", Now);

    [Fact]
    public void Register_CreaUsuarioSinBloqueo()
    {
        var user = NewUser();

        Assert.False(user.IsLockedOut(Now));
        Assert.Equal(UserRole.Member, user.Role);
        Assert.Equal(Now, user.CreatedAt);
    }

    [Fact]
    public void CincoIntentosFallidos_BloqueanLaCuenta()
    {
        var user = NewUser();

        for (var attempt = 0; attempt < User.MaxFailedAttempts; attempt++)
        {
            user.RegisterFailedLogin(Now);
        }

        Assert.True(user.IsLockedOut(Now));
    }

    [Fact]
    public void ElBloqueoExpiraConElTiempo()
    {
        var user = NewUser();
        for (var attempt = 0; attempt < User.MaxFailedAttempts; attempt++)
        {
            user.RegisterFailedLogin(Now);
        }

        Assert.False(user.IsLockedOut(Now.Add(User.LockoutDuration)));
    }

    [Fact]
    public void LoginExitoso_LimpiaIntentosYBbloqueo()
    {
        var user = NewUser();
        for (var attempt = 0; attempt < User.MaxFailedAttempts; attempt++)
        {
            user.RegisterFailedLogin(Now);
        }

        user.RegisterSuccessfulLogin();

        Assert.False(user.IsLockedOut(Now));
        Assert.Equal(0, user.FailedLoginAttempts);
    }
}
