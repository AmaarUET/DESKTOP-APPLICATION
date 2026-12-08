using desktop.Models;
using desktop.Service;

namespace desktop.Forms.StudentReports;

public partial class StudentReportsForm : Form
{
    private readonly StudentService _service = new();

    public StudentReportsForm()
    {
        InitializeComponent();
        StudentGridHelper.ConfigureGrid(_reportsGrid);
        LoadReport(_service.GetAllStudents);
    }

    private void btnAll_Click(object? sender, EventArgs e) => LoadReport(_service.GetAllStudents);
    private void btnPaid_Click(object? sender, EventArgs e) => LoadReport(_service.GetPaidStudents);
    private void btnPending_Click(object? sender, EventArgs e) => LoadReport(_service.GetPendingStudents);
    private void btnSort_Click(object? sender, EventArgs e) => LoadReport(_service.SortByTotalFeeDescending);

    private void LoadReport(Func<List<StudentModel>> fetcher)
    {
        try
        {
            BindReport(fetcher());
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void FilterByNameAndFee(object? sender, EventArgs e)
    {
        if (!TryGetFeeRange(out int minFee, out int maxFee)) return;

        try
        {
            List<StudentModel> results = _service.FilterByNameAndFeeRange(_nameKeywordBox.Text, minFee, maxFee);
            BindReport(results);
            if (results.Count == 0)
            {
                MessageBox.Show("No student records matched that name and fee range.");
            }
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void FilterByFeeRange(object? sender, EventArgs e)
    {
        if (!TryGetFeeRange(out int minFee, out int maxFee)) return;

        try
        {
            List<StudentModel> results = _service.SearchByTotalFeeRange(minFee, maxFee);
            BindReport(results);
            if (results.Count == 0)
            {
                MessageBox.Show("No student records found in that fee range.");
            }
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void ShowMatchCount(object? sender, EventArgs e)
    {
        if (!TryGetFeeRange(out int minFee, out int maxFee)) return;

        try
        {
            int count = _service.CountByNameAndFeeRange(_nameKeywordBox.Text, minFee, maxFee);
            MessageBox.Show($"Matching students count: {count}", "Match Count");
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private bool TryGetFeeRange(out int minFee, out int maxFee)
    {
        minFee = decimal.ToInt32(_minFeeBox.Value);
        maxFee = decimal.ToInt32(_maxFeeBox.Value);
        if (maxFee < minFee)
        {
            MessageBox.Show("Max Fee must be greater than or equal to Min Fee.");
            return false;
        }
        return true;
    }

    private void BindReport(List<StudentModel> students)
    {
        StudentGridHelper.BindStudents(_reportsGrid, students);
        int totalFee = students.Sum(s => s.TotalFee);
        int paidFee = students.Sum(s => s.PaidFee);
        int pendingFee = students.Sum(s => s.PendingFee);
        _summaryLabel.Text =
            $"Records: {students.Count}   |   Total Fee: {totalFee}   |   Paid: {paidFee}   |   Pending: {pendingFee}";
    }
}
