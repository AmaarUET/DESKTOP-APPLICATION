namespace desktop.Models;

public class StudentModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RollNo { get; set; } = string.Empty;
    public int TotalFee { get; set; }
    public int PaidFee { get; set; }
    public int PendingFee { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }

    public bool HasLogin => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);

    public StudentModel()
    {
    }

    public StudentModel(string name, string rollNo, int totalFee, int paidFee, int pendingFee,
        string? username = null, string? password = null)
        : this(0, name, rollNo, totalFee, paidFee, pendingFee, username, password)
    {
    }

    public StudentModel(int id, string name, string rollNo, int totalFee, int paidFee, int pendingFee,
        string? username = null, string? password = null)
    {
        Id = id;
        Name = name;
        RollNo = rollNo;
        TotalFee = totalFee;
        PaidFee = paidFee;
        PendingFee = pendingFee;
        Username = username;
        Password = password;
    }

    public override string ToString()
    {
        return $"{Id}|{Name}|{RollNo}|{TotalFee}|{PaidFee}|{PendingFee}|{Username ?? string.Empty}";
    }
}
