using desktop.Forms.StudentPortal;
using desktop.Service;

namespace desktop.Forms.StudentLogin;

public partial class StudentLoginForm : Form
{
    private readonly StudentService _studentService = new();

    public StudentLoginForm()
    {
        InitializeComponent();
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        try
        {
            var (student, message) = _studentService.AuthenticateStudent(txtUsername.Text, txtPassword.Text);
            if (student is null)
            {
                MessageBox.Show(message, "Login Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtUsername.Focus();
                return;
            }

            Hide();
            using (var portal = new StudentPortalForm(student))
            {
                portal.ShowDialog(this);
            }
            Close();
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
