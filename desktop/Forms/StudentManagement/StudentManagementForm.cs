using desktop.Models;
using desktop.Service;

namespace desktop.Forms.StudentManagement;

public partial class StudentManagementForm : Form
{
    private readonly StudentService _service = new();
    private int _selectedId;

    public StudentManagementForm()
    {
        InitializeComponent();
        StudentGridHelper.ConfigureGrid(_studentsGrid);
        LoadStudents(seedIfEmpty: true);
    }

    private void btnClear_Click(object? sender, EventArgs e) => ClearInputs();
    private void btnRefresh_Click(object? sender, EventArgs e) => LoadStudents(seedIfEmpty: false);
    private void btnShowAll_Click(object? sender, EventArgs e) => LoadStudents(seedIfEmpty: false);

    private void LoadStudents(bool seedIfEmpty)
    {
        try
        {
            if (seedIfEmpty)
            {
                _service.SeedDefaultStudentsIfEmpty();
            }
            StudentGridHelper.BindStudents(_studentsGrid, _service.GetAllStudents());
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void AddStudent(object? sender, EventArgs e)
    {
        if (!int.TryParse(_totalFeeBox.Text.Trim(), out int totalFee))
        {
            MessageBox.Show("Enter a valid numeric Total Fee.");
            return;
        }

        int paidFee = 0;
        if (!string.IsNullOrWhiteSpace(_paidFeeBox.Text) &&
            !int.TryParse(_paidFeeBox.Text.Trim(), out paidFee))
        {
            MessageBox.Show("Enter a valid numeric Initial Paid Fee.");
            return;
        }

        try
        {
            var (success, message) = _service.AddStudent(
                _nameBox.Text,
                _rollNoBox.Text,
                totalFee,
                paidFee,
                _usernameBox.Text,
                _passwordBox.Text);
            MessageBox.Show(message);
            if (success)
            {
                LoadStudents(seedIfEmpty: false);
                ClearInputs();
            }
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void UpdateStudent(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show("Select a student from the table first.");
            return;
        }

        if (!int.TryParse(_totalFeeBox.Text.Trim(), out int totalFee))
        {
            MessageBox.Show("Enter a valid numeric Total Fee.");
            return;
        }

        try
        {
            var (success, message) = _service.UpdateStudent(
                _selectedId,
                _nameBox.Text,
                _rollNoBox.Text,
                totalFee,
                _usernameBox.Text,
                _passwordBox.Text);
            MessageBox.Show(message);
            if (success)
            {
                LoadStudents(seedIfEmpty: false);
                ClearInputs();
            }
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void SaveLogin(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show("Select a student from the table first.");
            return;
        }

        try
        {
            var (success, message) = _service.SetStudentCredentials(_selectedId, _usernameBox.Text, _passwordBox.Text);
            MessageBox.Show(message);
            if (success)
            {
                LoadStudents(seedIfEmpty: false);
            }
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void RemoveLogin(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show("Select a student from the table first.");
            return;
        }

        try
        {
            var (success, message) = _service.SetStudentCredentials(_selectedId, null, null);
            MessageBox.Show(message);
            if (success)
            {
                _usernameBox.Clear();
                _passwordBox.Clear();
                LoadStudents(seedIfEmpty: false);
            }
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void DeleteStudent(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show("Select a student from the table first.");
            return;
        }

        if (MessageBox.Show($"Delete student {_nameBox.Text.Trim()} ({_rollNoBox.Text.Trim()})?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            var (success, message) = _service.DeleteStudent(_selectedId);
            MessageBox.Show(message);
            if (success)
            {
                LoadStudents(seedIfEmpty: false);
                ClearInputs();
            }
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void SearchByRollNo(object? sender, EventArgs e)
    {
        string rollNo = _searchBox.Text.Trim();
        if (rollNo.Length == 0)
        {
            MessageBox.Show("Enter a Roll No to search.");
            return;
        }

        try
        {
            StudentModel? student = _service.SearchByRollNo(rollNo);
            if (student is null)
            {
                StudentGridHelper.BindStudents(_studentsGrid, Array.Empty<StudentModel>());
                MessageBox.Show("No student found with that Roll No.");
                return;
            }
            StudentGridHelper.BindStudents(_studentsGrid, new[] { student });
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void SearchByName(object? sender, EventArgs e)
    {
        string keyword = _searchBox.Text.Trim();
        if (keyword.Length == 0)
        {
            MessageBox.Show("Enter a Name to search.");
            return;
        }

        try
        {
            List<StudentModel> matches = _service.SearchByName(keyword);
            StudentGridHelper.BindStudents(_studentsGrid, matches);
            if (matches.Count == 0)
            {
                MessageBox.Show("No students matched that name.");
            }
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void SortByTotalFee(object? sender, EventArgs e)
    {
        try
        {
            StudentGridHelper.BindStudents(_studentsGrid, _service.SortByTotalFeeDescending());
        }
        catch (Exception ex)
        {
            StudentGridHelper.ShowDatabaseError(ex);
        }
    }

    private void SelectStudent(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = _studentsGrid.Rows[e.RowIndex];
        _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
        _nameBox.Text = Convert.ToString(row.Cells["Name"].Value) ?? "";
        _rollNoBox.Text = Convert.ToString(row.Cells["RollNo"].Value) ?? "";
        _totalFeeBox.Text = Convert.ToString(row.Cells["TotalFee"].Value) ?? "";
        _paidFeeBox.Text = Convert.ToString(row.Cells["PaidFee"].Value) ?? "0";
        _paidFeeBox.ReadOnly = true;

        try
        {
            StudentModel? fullRecord = _service.SearchByRollNo(_rollNoBox.Text);
            _usernameBox.Text = fullRecord?.Username ?? "";
            _passwordBox.Text = fullRecord?.Password ?? "";
        }
        catch
        {
            _usernameBox.Clear();
            _passwordBox.Clear();
        }
    }

    private void ClearInputs()
    {
        _selectedId = 0;
        _nameBox.Clear();
        _rollNoBox.Clear();
        _totalFeeBox.Clear();
        _paidFeeBox.ReadOnly = false;
        _paidFeeBox.Text = "0";
        _usernameBox.Clear();
        _passwordBox.Clear();
        _nameBox.Focus();
    }
}
