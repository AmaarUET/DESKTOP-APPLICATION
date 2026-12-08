using desktop.Forms.FeeManagement;
using desktop.Forms.StudentManagement;
using desktop.Forms.StudentReports;

namespace desktop.Forms.AdminDashboard;

public partial class AdminDashboardForm : Form
{
    public AdminDashboardForm()
    {
        InitializeComponent();
    }

    private void btnManageStudents_Click(object? sender, EventArgs e)
    {
        using var form = new StudentManagementForm();
        form.ShowDialog(this);
    }

    private void btnFeeSubmission_Click(object? sender, EventArgs e)
    {
        using var form = new FeeSubmissionForm();
        form.ShowDialog(this);
    }

    private void btnReports_Click(object? sender, EventArgs e)
    {
        using var form = new StudentReportsForm();
        form.ShowDialog(this);
    }

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
