using desktop.Forms.AdminDashboard;
using desktop.Service;

namespace desktop.Forms.AdminLogin;

public partial class AdminLoginForm : Form
{
    private readonly AdminService _adminService = new();
    private int _attemptsRemaining = AdminService.MaxLoginAttempts;

    public AdminLoginForm()
    {
        InitializeComponent();
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        if (!_adminService.ValidateCredentials(txtUsername.Text, txtPassword.Text))
        {
            _attemptsRemaining--;
            if (_attemptsRemaining <= 0)
            {
                MessageBox.Show(
                    "Maximum login attempts exceeded.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
                return;
            }

            MessageBox.Show(
                $"Invalid username or password. Attempts remaining: {_attemptsRemaining}",
                "Login Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            txtPassword.Clear();
            txtUsername.Focus();
            return;
        }

        Hide();
        using (var dashboard = new AdminDashboardForm())
        {
            dashboard.ShowDialog(this);
        }
        Close();
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void lblUsername_Click(object sender, EventArgs e)
    {

    }
}
