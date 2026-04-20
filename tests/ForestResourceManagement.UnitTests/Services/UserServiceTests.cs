using FluentAssertions;
using ForestResourceManagement.Infrastructure.Logging;
using ForestResourceManagement.Infrastructure.PasswordHashing;
using ForestResourceManagement.Models;
using ForestResourceManagement.Services;
using ForestResourceManagement.UnitTests.Helpers;
using NSubstitute;

namespace ForestResourceManagement.UnitTests.Services;

public class UserServiceTests
{
    private readonly FrdbContext _db = TestDbFactory.NewInMemory();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly IAuditLogger _audit = Substitute.For<IAuditLogger>();
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _sut = new UserService(_db, _hasher, _audit);
    }

    [Fact]
    public void Login_ShouldReturnUser_WhenCredentialsValid()
    {
        Seed(username: "alice", passwordHash: "HASH", isActive: true);
        _hasher.Verify("plain", "HASH").Returns(true);

        var user = _sut.Login("alice", "plain");

        user.Should().NotBeNull();
        user!.Username.Should().Be("alice");
        _audit.Received().Log("alice", "Login success");
    }

    [Fact]
    public void Login_ShouldReturnNull_WhenUsernameUnknown()
    {
        var user = _sut.Login("ghost", "plain");

        user.Should().BeNull();
        _audit.Received().Log("ghost", "Login failed", "unknown user");
    }

    [Fact]
    public void Login_ShouldReturnNull_WhenUserInactive()
    {
        Seed(username: "bob", passwordHash: "HASH", isActive: false);

        var user = _sut.Login("bob", "plain");

        user.Should().BeNull();
        _audit.Received().Log("bob", "Login blocked", "account inactive");
    }

    [Fact]
    public void Login_ShouldReturnNull_WhenPasswordWrong()
    {
        Seed(username: "carol", passwordHash: "HASH", isActive: true);
        _hasher.Verify("wrong", "HASH").Returns(false);

        var user = _sut.Login("carol", "wrong");

        user.Should().BeNull();
        _audit.Received().Log("carol", "Login failed", "wrong password");
    }

    [Theory]
    [InlineData(null, "pwd")]
    [InlineData("", "pwd")]
    [InlineData("user", "")]
    public void Login_ShouldReturnNull_WhenInputsMissing(string? user, string? pwd)
    {
        _sut.Login(user!, pwd!).Should().BeNull();
    }

    [Fact]
    public void Create_ShouldHashPasswordAndAssignGuid()
    {
        _hasher.Hash("super-secret-password").Returns("HASHED");

        var user = new UserAccount
        {
            Username = "dan",
            Phone = string.Empty,
            Email = string.Empty,
            Info = string.Empty,
            Password = string.Empty,
        };
        _sut.Create(user, "super-secret-password");

        _db.UserAccounts.Should().ContainSingle(u => u.Username == "dan"
            && u.Password == "HASHED"
            && u.Uid != Guid.Empty
            && u.IsActive);
    }

    [Fact]
    public void Create_ShouldThrow_WhenPasswordTooShort()
    {
        Action act = () => _sut.Create(new UserAccount
        {
            Username = "x",
            Phone = "", Email = "", Info = "", Password = "",
        }, "short");

        act.Should().Throw<ArgumentException>().WithParameterName("plainPassword");
    }

    private void Seed(string username, string passwordHash, bool isActive)
    {
        _db.UserAccounts.Add(new UserAccount
        {
            Uid = Guid.NewGuid(),
            Username = username,
            Password = passwordHash,
            Phone = string.Empty,
            Email = string.Empty,
            Info = string.Empty,
            IsActive = isActive,
        });
        _db.SaveChanges();
    }
}
