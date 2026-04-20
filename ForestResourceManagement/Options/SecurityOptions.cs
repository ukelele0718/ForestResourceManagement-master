namespace ForestResourceManagement.Options;

public sealed class SecurityOptions
{
    public const string SectionName = "Security";

    public int MaxFailedLoginAttempts { get; set; } = 5;
    public int AccountLockoutMinutes { get; set; } = 15;
    public int BcryptWorkFactor { get; set; } = 12;
}
