using FluentAssertions;
using ForestResourceManagement.Infrastructure.PasswordHashing;
using Microsoft.Extensions.Options;
using FrmSecurityOptions = ForestResourceManagement.Options.SecurityOptions;

namespace ForestResourceManagement.UnitTests.Infrastructure;

public class BcryptPasswordHasherTests
{
    private readonly BcryptPasswordHasher _sut = new(
        Microsoft.Extensions.Options.Options.Create(
            new FrmSecurityOptions { BcryptWorkFactor = 4 }));

    [Fact]
    public void Hash_ShouldProduceDifferentOutput_ForSameInput()
    {
        var a = _sut.Hash("secret-password");
        var b = _sut.Hash("secret-password");
        a.Should().NotBe(b, "bcrypt salts each hash");
    }

    [Fact]
    public void Verify_ShouldReturnTrue_ForCorrectPassword()
    {
        var hash = _sut.Hash("secret-password");
        _sut.Verify("secret-password", hash).Should().BeTrue();
    }

    [Fact]
    public void Verify_ShouldReturnFalse_ForWrongPassword()
    {
        var hash = _sut.Hash("secret-password");
        _sut.Verify("other-password", hash).Should().BeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Hash_ShouldThrow_OnBlankInput(string input)
    {
        Action act = () => _sut.Hash(input);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Verify_ShouldReturnFalse_OnMalformedHash()
    {
        _sut.Verify("pwd", "not-a-bcrypt-hash").Should().BeFalse();
    }
}
