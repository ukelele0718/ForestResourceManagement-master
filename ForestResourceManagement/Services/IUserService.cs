using ForestResourceManagement.Models;

namespace ForestResourceManagement.Services;

public interface IUserService
{
    public UserAccount? Login(string username, string password);
    public UserAccount? GetByUsername(string username);
    public IReadOnlyList<UserAccount> List();
    public void Create(UserAccount user, string plainPassword);
    public void Update(UserAccount user);
    public void SetActive(Guid uid, bool active);
    public void ChangePassword(Guid uid, string newPlainPassword);
    public void AssignRoleGroup(Guid uid, Guid? roleGroupId);
}
