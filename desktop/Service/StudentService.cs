using desktop.Models;
using desktop.Repository;

namespace desktop.Service;

public class StudentService
{
    private readonly StudentRepository _repository;

    public StudentService() : this(new StudentRepository())
    {
    }

    public StudentService(StudentRepository repository)
    {
        _repository = repository;
    }

    public void SeedDefaultStudentsIfEmpty()
    {
        if (_repository.GetAll().Count > 0)
        {
            return;
        }

        var defaults = new[]
        {
            new StudentModel("AMAAR", "2026s-cs-7", 700000, 0, 700000),
            new StudentModel("ARMAN", "2026s-cs-3", 800000, 0, 800000),
            new StudentModel("SAMIE", "2026s-cs-9", 900000, 0, 900000),
            new StudentModel("TALAL", "2026s-cs-4", 400000, 0, 400000),
            new StudentModel("AHMAD", "2026s-cs-6", 500000, 0, 500000)
        };

        foreach (StudentModel student in defaults)
        {
            _repository.Create(student);
        }
    }

    public (bool Success, string Message) AddStudent(
        string name,
        string rollNo,
        int totalFee,
        int paidFee = 0,
        string? username = null,
        string? password = null)
    {
        name = name.Trim();
        rollNo = rollNo.Trim();
        username = string.IsNullOrWhiteSpace(username) ? null : username.Trim();
        password = string.IsNullOrWhiteSpace(password) ? null : password.Trim();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(rollNo))
        {
            return (false, "Name and Roll No are required.");
        }

        if (totalFee <= 0)
        {
            return (false, "Total fee must be greater than 0.");
        }

        if (paidFee < 0 || paidFee > totalFee)
        {
            return (false, "Paid fee must be between 0 and Total fee.");
        }

        if ((username is null) != (password is null))
        {
            return (false, "Provide both Student Username and Password, or leave both blank.");
        }

        if (_repository.FindByRollNo(rollNo) is not null)
        {
            return (false, "A student with this Roll No already exists.");
        }

        if (username is not null && _repository.FindByUsername(username) is not null)
        {
            return (false, "That Student Username is already assigned to another student.");
        }

        int pendingFee = totalFee - paidFee;
        var student = new StudentModel(name, rollNo, totalFee, paidFee, pendingFee, username, password);
        bool created = _repository.Create(student);
        return created
            ? (true, "Student added successfully.")
            : (false, "Failed to add student to the database.");
    }

    public (bool Success, string Message) UpdateStudent(
        int id,
        string name,
        string rollNo,
        int totalFee,
        string? username = null,
        string? password = null)
    {
        name = name.Trim();
        rollNo = rollNo.Trim();
        username = string.IsNullOrWhiteSpace(username) ? null : username.Trim();
        password = string.IsNullOrWhiteSpace(password) ? null : password.Trim();

        if (id <= 0)
        {
            return (false, "Select a student first.");
        }

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(rollNo))
        {
            return (false, "Name and Roll No are required.");
        }

        if (totalFee <= 0)
        {
            return (false, "Total fee must be greater than 0.");
        }

        if ((username is null) != (password is null))
        {
            return (false, "Provide both Student Username and Password, or leave both blank.");
        }

        StudentModel? existing = _repository.FindById(id);
        if (existing is null)
        {
            return (false, "Student not found.");
        }

        if (totalFee < existing.PaidFee)
        {
            return (false, $"Total fee cannot be less than already paid fee ({existing.PaidFee}).");
        }

        StudentModel? duplicateRoll = _repository.FindByRollNo(rollNo);
        if (duplicateRoll is not null && duplicateRoll.Id != id)
        {
            return (false, "Another student already uses this Roll No.");
        }

        if (username is not null)
        {
            StudentModel? duplicateUsername = _repository.FindByUsername(username);
            if (duplicateUsername is not null && duplicateUsername.Id != id)
            {
                return (false, "Another student already uses this Username.");
            }
        }

        existing.Name = name;
        existing.RollNo = rollNo;
        existing.TotalFee = totalFee;
        existing.PendingFee = totalFee - existing.PaidFee;
        existing.Username = username;
        existing.Password = password;

        bool updated = _repository.Update(existing);
        return updated
            ? (true, "Student updated successfully.")
            : (false, "Failed to update student.");
    }

    public (bool Success, string Message) SetStudentCredentials(int id, string? username, string? password)
    {
        if (id <= 0)
        {
            return (false, "Select a student first.");
        }

        StudentModel? existing = _repository.FindById(id);
        if (existing is null)
        {
            return (false, "Student not found.");
        }

        username = string.IsNullOrWhiteSpace(username) ? null : username.Trim();
        password = string.IsNullOrWhiteSpace(password) ? null : password.Trim();

        if (username is null && password is null)
        {
            bool cleared = _repository.UpdateCredentials(id, null, null);
            return cleared
                ? (true, "Student login access removed.")
                : (false, "Failed to remove student login.");
        }

        if (username is null || password is null)
        {
            return (false, "Both Username and Password are required to assign a login.");
        }

        StudentModel? duplicate = _repository.FindByUsername(username);
        if (duplicate is not null && duplicate.Id != id)
        {
            return (false, "That Username is already assigned to another student.");
        }

        bool saved = _repository.UpdateCredentials(id, username, password);
        return saved
            ? (true, "Student login credentials saved.")
            : (false, "Failed to save student login credentials.");
    }

    public (bool Success, string Message) DeleteStudent(int id)
    {
        if (id <= 0)
        {
            return (false, "Select a student first.");
        }

        bool deleted = _repository.Delete(id);
        return deleted
            ? (true, "Student deleted successfully.")
            : (false, "Student not found.");
    }

    public List<StudentModel> GetAllStudents()
    {
        return _repository.GetAll();
    }

    public StudentModel? SearchByRollNo(string rollNo)
    {
        if (string.IsNullOrWhiteSpace(rollNo))
        {
            return null;
        }
        return _repository.FindByRollNo(rollNo.Trim());
    }

    public List<StudentModel> SearchByName(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return new List<StudentModel>();
        }
        return _repository.FindByName(keyword.Trim());
    }

    public (StudentModel? Student, string Message) AuthenticateStudent(string username, string password)
    {
        username = username.Trim();

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return (null, "Username and Password are required.");
        }

        StudentModel? student = _repository.FindByUsername(username);
        if (student is null || !student.HasLogin || student.Password != password)
        {
            return (null, "Access denied. Invalid credentials or login not assigned by Finance Manager.");
        }

        return (student, "Login successful.");
    }

    public (StudentModel? Student, string Message) GetFeeDetail(string rollNo, string name)
    {
        rollNo = rollNo.Trim();
        name = name.Trim();

        if (string.IsNullOrWhiteSpace(rollNo))
        {
            return (null, "Enter a Roll No.");
        }

        StudentModel? student = _repository.FindByRollNo(rollNo);
        if (student is null || (!string.IsNullOrWhiteSpace(name) && !student.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            return (null, "Student does not exist.");
        }

        return (student, "Student found.");
    }

    public (bool Success, string Message, StudentModel? Student) SubmitFee(string rollNo, string name, int amount)
    {
        var (student, lookupMessage) = GetFeeDetail(rollNo, name);
        if (student is null)
        {
            return (false, lookupMessage, null);
        }

        if (student.PendingFee == 0)
        {
            return (false, "This student has no pending fee.", student);
        }

        if (amount != student.PendingFee)
        {
            return (false, $"INVALID! Please pay the total pending fee ({student.PendingFee}).", student);
        }

        student.PaidFee += amount;
        student.PendingFee -= amount;

        bool updated = _repository.Update(student);
        return updated
            ? (true, "Fee submitted successfully.", student)
            : (false, "Failed to update fee in database.", null);
    }

    public List<StudentModel> GetPaidStudents()
    {
        return _repository.GetAll()
            .Where(s => s.PaidFee > 0)
            .ToList();
    }

    public List<StudentModel> GetPendingStudents()
    {
        return _repository.GetAll()
            .Where(s => s.PendingFee > 0)
            .ToList();
    }

    public List<StudentModel> FilterByNameAndFeeRange(string keyword, int minFee, int maxFee)
    {
        string normalized = keyword.Trim().ToLowerInvariant();
        return _repository.GetAll()
            .Where(s =>
                (string.IsNullOrEmpty(normalized) || s.Name.ToLowerInvariant().Contains(normalized)) &&
                s.TotalFee >= minFee &&
                s.TotalFee <= maxFee)
            .ToList();
    }

    public int CountByNameAndFeeRange(string keyword, int minFee, int maxFee)
    {
        return FilterByNameAndFeeRange(keyword, minFee, maxFee).Count;
    }

    public List<StudentModel> SearchByTotalFeeRange(int minFee, int maxFee)
    {
        return _repository.GetAll()
            .Where(s => s.TotalFee >= minFee && s.TotalFee <= maxFee)
            .ToList();
    }

    public List<StudentModel> SortByTotalFeeDescending()
    {
        return _repository.GetAll()
            .OrderByDescending(s => s.TotalFee)
            .ToList();
    }
}
