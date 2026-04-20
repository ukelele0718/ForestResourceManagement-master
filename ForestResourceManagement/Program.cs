using ForestResourceManagement.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace ForestResourceManagement;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            AppHost.Build();
            using var scope = AppHost.Services.CreateScope();
            var login = scope.ServiceProvider.GetRequiredService<Login>();
            Application.Run(login);
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Fatal error while starting application");
            MessageBox.Show(
                $"Ứng dụng gặp lỗi khi khởi động:\n\n{ex.Message}\n\nXem chi tiết trong logs/.",
                "Lỗi nghiêm trọng",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            AppHost.Shutdown();
        }
    }
}
