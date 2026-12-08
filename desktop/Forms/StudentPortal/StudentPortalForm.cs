using desktop.Models;
using desktop.Service;

namespace desktop.Forms.StudentPortal;

public partial class StudentPortalForm : Form
{
    private readonly StudentService _service = new();
    private StudentModel _student;

    public StudentPortalForm(StudentModel student)
    {
        _student = student;
        InitializeComponent();
        DisplayStudentDetails();
    }

    private void btnFillPending_Click(object? sender, EventArgs e) => _amountBox.Text = _student.PendingFee.ToString();
    private void btnRefresh_Click(object? sender, EventArgs e) => RefreshStudent();
    private void btnLogout_Click(object? sender, EventArgs e) => Close();

    private void DisplayStudentDetails()
    {
        _welcomeLabel.Text = $"Welcome, {_student.Name} ({_student.RollNo})";
        _detailsLabel.Text =
            $"Student ID:   {_student.Id}\n" +
            $"Username:     {_student.Username ?? "(Not Assigned)"}\n" +
            $"Name:         {_student.Name}\n" +
            $"Roll No:      {_student.RollNo}\n" +
            $"Total Fee:    {_student.TotalFee}   |   Paid Fee: {_student.PaidFee}   |   Pending Fee: {_student.PendingFee}";
    }

    private void RefreshStudent()
    {
        try
        {
            StudentModel? latest = _service.SearchByRollNo(_student.RollNo);
            if (latest is null)
            {
                MessageBox.Show("Your student record could not be found.");
                Close();
                return;
            }
            _student = latest;
            DisplayStudentDetails();
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void SubmitFee(object? sender, EventArgs e)
    {
        if (!int.TryParse(_amountBox.Text.Trim(), out int amount))
        {
            MessageBox.Show("Enter a valid numeric fee amount.");
            return;
        }

        try
        {
            var (success, message, updatedStudent) = _service.SubmitFee(_student.RollNo, _student.Name, amount);
            MessageBox.Show(
                message,
                success ? "Success" : "Payment Error",
                MessageBoxButtons.OK,
                success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (updatedStudent is not null)
            {
                _student = updatedStudent;
                DisplayStudentDetails();
            }
            if (success)
            {
                _amountBox.Clear();
            }
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    
}
