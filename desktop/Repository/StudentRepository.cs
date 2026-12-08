using desktop.DataBase;
using desktop.Models;
using Microsoft.Data.SqlClient;

namespace desktop.Repository;

public class StudentRepository
{
    private const string SelectColumns = "Id, Name, RollNo, TotalFee, PaidFee, PendingFee, Username, Password";

    public bool Create(StudentModel student)
    {
        using (SqlConnection conn = Database.CreateConnection())
        {
            string query = "INSERT INTO dbo.Students (Name, RollNo, TotalFee, PaidFee, PendingFee, Username, Password) " +
                           "VALUES (@Name, @RollNo, @TotalFee, @PaidFee, @PendingFee, @Username, @Password)";
            using SqlCommand cmd = new SqlCommand(query, conn);
            AddStudentParameters(cmd, student);

            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
    }

    public bool Update(StudentModel student)
    {
        using (SqlConnection conn = Database.CreateConnection())
        {
            string query = "UPDATE dbo.Students " +
                           "SET Name = @Name, RollNo = @RollNo, TotalFee = @TotalFee, PaidFee = @PaidFee, PendingFee = @PendingFee, " +
                           "Username = @Username, Password = @Password " +
                           "WHERE Id = @Id";
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", student.Id);
            AddStudentParameters(cmd, student);

            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
    }

    public bool UpdateCredentials(int id, string? username, string? password)
    {
        using (SqlConnection conn = Database.CreateConnection())
        {
            string query = "UPDATE dbo.Students SET Username = @Username, Password = @Password WHERE Id = @Id";
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Username", string.IsNullOrWhiteSpace(username) ? DBNull.Value : username.Trim());
            cmd.Parameters.AddWithValue("@Password", string.IsNullOrWhiteSpace(password) ? DBNull.Value : password.Trim());

            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
    }

    public bool Delete(int id)
    {
        using (SqlConnection conn = Database.CreateConnection())
        {
            string query = "DELETE FROM dbo.Students WHERE Id = @Id";
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
    }

    public List<StudentModel> GetAll()
    {
        List<StudentModel> students = new List<StudentModel>();
        using (SqlConnection conn = Database.CreateConnection())
        {
            string query = $"SELECT {SelectColumns} FROM dbo.Students ORDER BY RollNo";
            using SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                students.Add(ReadStudent(reader));
            }
        }
        return students;
    }

    public StudentModel? GetStudentByName(string name)
    {
        return FindSingle($"SELECT {SelectColumns} FROM dbo.Students WHERE Name = @Name", "@Name", name);
    }

    public List<StudentModel> FindByName(string keyword)
    {
        List<StudentModel> students = new List<StudentModel>();
        using (SqlConnection conn = Database.CreateConnection())
        {
            string query = $"SELECT {SelectColumns} FROM dbo.Students WHERE Name LIKE @Keyword ORDER BY RollNo";
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Keyword", $"%{keyword}%");

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                students.Add(ReadStudent(reader));
            }
        }
        return students;
    }

    public StudentModel? FindByRollNo(string rollNo)
    {
        return FindSingle($"SELECT {SelectColumns} FROM dbo.Students WHERE RollNo = @RollNo", "@RollNo", rollNo);
    }

    public StudentModel? FindByUsername(string username)
    {
        return FindSingle($"SELECT {SelectColumns} FROM dbo.Students WHERE Username = @Username", "@Username", username);
    }

    public StudentModel? FindById(int id)
    {
        return FindSingle($"SELECT {SelectColumns} FROM dbo.Students WHERE Id = @Id", "@Id", id);
    }

    private static StudentModel? FindSingle(string query, string paramName, object value)
    {
        using (SqlConnection conn = Database.CreateConnection())
        {
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue(paramName, value);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return ReadStudent(reader);
            }
        }
        return null;
    }

    private static void AddStudentParameters(SqlCommand cmd, StudentModel student)
    {
        cmd.Parameters.AddWithValue("@Name", student.Name);
        cmd.Parameters.AddWithValue("@RollNo", student.RollNo);
        cmd.Parameters.AddWithValue("@TotalFee", student.TotalFee);
        cmd.Parameters.AddWithValue("@PaidFee", student.PaidFee);
        cmd.Parameters.AddWithValue("@PendingFee", student.PendingFee);
        cmd.Parameters.AddWithValue("@Username", string.IsNullOrWhiteSpace(student.Username) ? DBNull.Value : student.Username.Trim());
        cmd.Parameters.AddWithValue("@Password", string.IsNullOrWhiteSpace(student.Password) ? DBNull.Value : student.Password.Trim());
    }

    private static StudentModel ReadStudent(SqlDataReader reader)
    {
        int id = Convert.ToInt32(reader["Id"]);
        string name = reader["Name"].ToString() ?? string.Empty;
        string rollNo = reader["RollNo"].ToString() ?? string.Empty;
        int totalFee = Convert.ToInt32(reader["TotalFee"]);
        int paidFee = Convert.ToInt32(reader["PaidFee"]);
        int pendingFee = Convert.ToInt32(reader["PendingFee"]);
        string? username = reader["Username"] == DBNull.Value ? null : reader["Username"].ToString();
        string? password = reader["Password"] == DBNull.Value ? null : reader["Password"].ToString();

        return new StudentModel(id, name, rollNo, totalFee, paidFee, pendingFee, username, password);
    }
}
