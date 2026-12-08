using SolidAuth.Domain.Users;

namespace SolidAuth.UnitTests.Domain;

/// <summary>Tests de la política de contraseñas.</summary>
public sealed class PasswordTests
{
    [Fact]
    public void Create_AceptaPasswordQueCumpleLaPolitica()
    {
        var password = Password.Create("segura12345");

        Assert.Equal("segura12345", password.Value);
    }

    [Theory]
    [InlineData("corta1")]                 // menos de 10
    [InlineData("solamenteletras")]        // sin números
    [InlineData("1234567890")]             // sin letras
    public void Create_RechazaPasswordsDebiles(string input)
    {
        Assert.Throws<WeakPasswordException>(() => Password.Create(input));
    }

    [Fact]
    public void ToString_OcultaElValorEnClaro()
    {
        var password = Password.Create("segura12345");

        Assert.DoesNotContain("segura", password.ToString());
    }
}
