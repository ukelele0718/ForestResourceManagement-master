using ForestResourceManagement.Infrastructure;
using ForestResourceManagement.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ForestResourceManagement;

public partial class Login : Form
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IUserService _userService;

    public Login(IServiceScopeFactory scopeFactory, IUserService userService)
    {
        _scopeFactory = scopeFactory;
        _userService = userService;
        InitializeComponent();
    }

    private void button2_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        var username = tbusername.Text.Trim();
        var password = tbpassword.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu.",
                "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        UseWaitCursor = true;
        try
        {
            var user = _userService.Login(username, password);
            if (user is null)
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu, hoặc tài khoản đã bị khoá.",
                    "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbpassword.Clear();
                tbpassword.Focus();
                return;
            }

            var scope = _scopeFactory.CreateScope();
            var mainUi = scope.ServiceProvider.GetRequiredService<MainUI>();
            mainUi.SetCurrentUser(user.Username);
            mainUi.FormClosed += (_, _) =>
            {
                scope.Dispose();
                Show();
            };
            mainUi.Show();
            Hide();
        }
        finally
        {
            UseWaitCursor = false;
        }
    }
}
