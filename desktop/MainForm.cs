using desktop.Forms.AdminLogin;
using desktop.Forms.StudentLogin;

namespace desktop;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }

    private void btnAdminLogin_Click(object? sender, EventArgs e)
    {
        using var loginForm = new AdminLoginForm();
        loginForm.ShowDialog(this);
    }

    private void btnStudentLogin_Click(object? sender, EventArgs e)
    {
        using var loginForm = new StudentLoginForm();
        loginForm.ShowDialog(this);
    }

    private void btnExit_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
