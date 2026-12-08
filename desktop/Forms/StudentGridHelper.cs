using desktop.Models;
using System.Data;

namespace desktop.Forms;

internal static class StudentGridHelper
{
    public static void ConfigureGrid(DataGridView grid)
    {
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = Color.White;
    }

    public static void BindStudents(DataGridView grid, IEnumerable<StudentModel> students)
    {
        var table = new DataTable();
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("RollNo", typeof(string));
        table.Columns.Add("TotalFee", typeof(int));
        table.Columns.Add("PaidFee", typeof(int));
        table.Columns.Add("PendingFee", typeof(int));
        table.Columns.Add("LoginUsername", typeof(string));

        foreach (StudentModel s in students)
        {
            string loginDisplay = s.HasLogin ? s.Username! : "(Not Assigned)";
            table.Rows.Add(s.Id, s.Name, s.RollNo, s.TotalFee, s.PaidFee, s.PendingFee, loginDisplay);
        }

        grid.DataSource = table;
        if (grid.Columns.Count == 7)
        {
            grid.Columns["Id"]!.HeaderText = "ID";
            grid.Columns["Id"]!.FillWeight = 40;
            grid.Columns["Name"]!.HeaderText = "Name";
            grid.Columns["RollNo"]!.HeaderText = "Roll No";
            grid.Columns["TotalFee"]!.HeaderText = "Total Fee";
            grid.Columns["PaidFee"]!.HeaderText = "Paid Fee";
            grid.Columns["PendingFee"]!.HeaderText = "Pending Fee";
            grid.Columns["LoginUsername"]!.HeaderText = "Student Login";
        }
    }

    public static void ShowDatabaseError(Exception ex)
    {
        MessageBox.Show(
            "Database operation failed:\n" + ex.Message,
            "Database Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
