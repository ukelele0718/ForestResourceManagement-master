namespace ForestResourceManagement.Infrastructure.Logging;

public interface IAuditLogger
{
    public void Log(string username, string action);
    public void Log(string username, string action, string? detail);
}
