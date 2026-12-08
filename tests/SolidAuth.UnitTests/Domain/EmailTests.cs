using SolidAuth.Domain.Users;

namespace SolidAuth.UnitTests.Domain;

/// <summary>
/// Tests del value object Email: normalización y rechazo de formatos inválidos.
/// </summary>
public sealed class EmailTests
{
    [Theory]
    [InlineData("  Roque@Example.COM ", "roque@example.com")]
    [InlineData("user@sub.domain.com", "user@sub.domain.com")]
    public void Create_NormalizaYDevuelveMinusculas(string input, string expected)
    {
        Assert.Equal(expected, Email.Create(input).Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("sin-arroba.com")]
    [InlineData("dos@@example.com")]
    [InlineData("user@localhost")]
    [InlineData("user@.com")]
    [InlineData("user@example.")]
    [InlineData("con espacio@example.com")]
    public void Create_RechazaFormatosInvalidos(string input)
    {
        Assert.Throws<InvalidEmailException>(() => Email.Create(input));
    }

    [Fact]
    public void DosEmailsConMismoValorNormalizado_SonIguales()
    {
        Assert.Equal(Email.Create("A@B.com"), Email.Create(" a@b.COM "));
    }
}
