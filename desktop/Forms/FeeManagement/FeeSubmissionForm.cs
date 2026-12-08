using desktop.Models;
using desktop.Service;

namespace desktop.Forms.FeeManagement;

public partial class FeeSubmissionForm : Form
{
    private readonly StudentService _service = new();

    public FeeSubmissionForm()
    {
        InitializeComponent();
        StudentGridHelper.ConfigureGrid(_studentsGrid);
        LoadAllStudents();
    }

    private void btnClear_Click(object? sender, EventArgs e) => ClearInputs();
    private void btnAll_Click(object? sender, EventArgs e) => LoadAllStudents();
    private void btnPaid_Click(object? sender, EventArgs e) => LoadPaidStudents();
    private void btnPending_Click(object? sender, EventArgs e) => LoadPendingStudents();

    private void LoadAllStudents()
    {
        try
        {
            StudentGridHelper.BindStudents(_studentsGrid, _service.GetAllStudents());
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void LoadPaidStudents()
    {
        try
        {
            StudentGridHelper.BindStudents(_studentsGrid, _service.GetPaidStudents());
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void LoadPendingStudents()
    {
        try
        {
            StudentGridHelper.BindStudents(_studentsGrid, _service.GetPendingStudents());
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void CheckFeeDetail(object? sender, EventArgs e)
    {
        try
        {
            var (student, message) = _service.GetFeeDetail(_rollNoBox.Text, _nameBox.Text);
            if (student is null)
            {
                lblDetail.Text = message;
                MessageBox.Show(message);
                return;
            }
            DisplayStudentSummary(student);
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void FillPendingAmount(object? sender, EventArgs e)
    {
        try
        {
            var (student, message) = _service.GetFeeDetail(_rollNoBox.Text, _nameBox.Text);
            if (student is null)
            {
                MessageBox.Show(message);
                return;
            }
            _amountBox.Text = student.PendingFee.ToString();
            DisplayStudentSummary(student);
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
            var (success, message, updatedStudent) = _service.SubmitFee(_rollNoBox.Text, _nameBox.Text, amount);
            MessageBox.Show(
                message,
                success ? "Success" : "Payment Error",
                MessageBoxButtons.OK,
                success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (updatedStudent is not null)
            {
                DisplayStudentSummary(updatedStudent);
            }
            if (success)
            {
                _amountBox.Clear();
                LoadAllStudents();
            }
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void SelectStudentFromGrid(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = _studentsGrid.Rows[e.RowIndex];
        _rollNoBox.Text = Convert.ToString(row.Cells["RollNo"].Value) ?? "";
        _nameBox.Text = Convert.ToString(row.Cells["Name"].Value) ?? "";

        int total = Convert.ToInt32(row.Cells["TotalFee"].Value);
        int paid = Convert.ToInt32(row.Cells["PaidFee"].Value);
        int pending = Convert.ToInt32(row.Cells["PendingFee"].Value);
        lblDetail.Text =
            $"Student: {_nameBox.Text} ({_rollNoBox.Text})\n" +
            $"Total Fee: {total} | Paid Fee: {paid} | Pending Fee: {pending}";
    }

    private void DisplayStudentSummary(StudentModel student)
    {
        _nameBox.Text = student.Name;
        _rollNoBox.Text = student.RollNo;
        lblDetail.Text =
            $"Student: {student.Name} ({student.RollNo})\n" +
            $"Total Fee: {student.TotalFee} | Paid Fee: {student.PaidFee} | Pending Fee: {student.PendingFee}";
    }

    private void ClearInputs()
    {
        _rollNoBox.Clear();
        _nameBox.Clear();
        _amountBox.Clear();
        lblDetail.Text = "Select a student or enter Roll No to view fee details.";
    }
}
