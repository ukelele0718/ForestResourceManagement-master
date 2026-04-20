using ForestResourceManagement.Infrastructure.Logging;
using ForestResourceManagement.Infrastructure.PasswordHashing;
using ForestResourceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ForestResourceManagement.Services;

public sealed class UserService : IUserService
{
    private readonly FrdbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IAuditLogger _audit;

    public UserService(FrdbContext db, IPasswordHasher hasher, IAuditLogger audit)
    {
        _db = db;
        _hasher = hasher;
        _audit = audit;
    }

    public UserAccount? Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
        {
            return null;
        }

        var user = _db.UserAccounts.AsNoTracking()
            .FirstOrDefault(u => u.Username == username);

        if (user is null)
        {
            _audit.Log(username, "Login failed", "unknown user");
            return null;
        }

        if (!user.IsActive)
        {
            _audit.Log(username, "Login blocked", "account inactive");
            return null;
        }

        if (!_hasher.Verify(password, user.Password))
        {
            _audit.Log(username, "Login failed", "wrong password");
            return null;
        }

        _audit.Log(username, "Login success");
        return user;
    }

    public UserAccount? GetByUsername(string username) =>
        _db.UserAccounts.AsNoTracking().FirstOrDefault(u => u.Username == username);

    public IReadOnlyList<UserAccount> List() =>
        _db.UserAccounts.AsNoTracking().ToList();

    public void Create(UserAccount user, string plainPassword)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentException.ThrowIfNullOrWhiteSpace(plainPassword);
        if (plainPassword.Length < 8)
        {
            throw new ArgumentException("Password must be at least 8 characters.", nameof(plainPassword));
        }

        user.Uid = user.Uid == Guid.Empty ? Guid.NewGuid() : user.Uid;
        user.Password = _hasher.Hash(plainPassword);
        user.IsActive = true;
        _db.UserAccounts.Add(user);
        _db.SaveChanges();
        _audit.Log(user.Username, "User created");
    }

    public void Update(UserAccount user)
    {
        ArgumentNullException.ThrowIfNull(user);
        _db.UserAccounts.Update(user);
        _db.SaveChanges();
        _audit.Log(user.Username, "User updated");
    }

    public void SetActive(Guid uid, bool active)
    {
        var u = _db.UserAccounts.FirstOrDefault(x => x.Uid == uid);
        if (u is null) return;
        u.IsActive = active;
        _db.SaveChanges();
        _audit.Log(u.Username, active ? "User unbanned" : "User banned");
    }

    public void ChangePassword(Guid uid, string newPlainPassword)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newPlainPassword);
        if (newPlainPassword.Length < 8)
        {
            throw new ArgumentException("Password must be at least 8 characters.", nameof(newPlainPassword));
        }

        var u = _db.UserAccounts.FirstOrDefault(x => x.Uid == uid);
        if (u is null) return;
        u.Password = _hasher.Hash(newPlainPassword);
        _db.SaveChanges();
        _audit.Log(u.Username, "Password changed");
    }

    public void AssignRoleGroup(Guid uid, Guid? roleGroupId)
    {
        var u = _db.UserAccounts.FirstOrDefault(x => x.Uid == uid);
        if (u is null) return;
        u.RoleGroupId = roleGroupId;
        _db.SaveChanges();
        _audit.Log(u.Username, "Role group assigned", roleGroupId?.ToString() ?? "(none)");
    }
}
