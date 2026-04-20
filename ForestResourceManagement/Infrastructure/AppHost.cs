using ForestResourceManagement.Infrastructure.Logging;
using ForestResourceManagement.Infrastructure.PasswordHashing;
using ForestResourceManagement.Models;
using ForestResourceManagement.Options;
using ForestResourceManagement.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;

namespace ForestResourceManagement.Infrastructure;

/// <summary>
/// Root DI container + configuration bootstrap. Exposed as a static so Forms can resolve dependencies.
/// </summary>
public static class AppHost
{
    private static IHost? _host;

    public static IServiceProvider Services =>
        _host?.Services ?? throw new InvalidOperationException("AppHost is not initialized. Call Build() first.");

    public static void Build()
    {
        var builder = Host.CreateApplicationBuilder();

        builder.Configuration
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
            .AddUserSecrets(typeof(AppHost).Assembly, optional: true)
            .AddEnvironmentVariables();

        var logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .Enrich.FromLogContext()
            .CreateLogger();
        Log.Logger = logger;
        builder.Logging.ClearProviders();
        builder.Logging.AddSerilog(logger, dispose: true);

        var services = builder.Services;

        services.Configure<SecurityOptions>(builder.Configuration.GetSection(SecurityOptions.SectionName));

        services.AddDbContext<FrdbContext>(opt =>
        {
            var cs = builder.Configuration.GetConnectionString("Frdb")
                ?? throw new InvalidOperationException("Connection string 'Frdb' is missing.");
            opt.UseSqlServer(cs);
        });

        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<IAuditLogger, DbAuditLogger>();

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IHuyenService, HuyenService>();
        services.AddScoped<IXaService, XaService>();
        services.AddScoped<IInstructionService, InstructionService>();
        services.AddScoped<ILogQueryService, LogQueryService>();

        services.AddTransient<Login>();
        services.AddTransient<MainUI>();

        _host = builder.Build();
    }

    public static void Shutdown()
    {
        _host?.Dispose();
        Log.CloseAndFlush();
    }
}
