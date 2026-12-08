namespace desktop.Service;

public class AdminService
{
    public const int MaxLoginAttempts = 3;
    private const string AdminUsername = "AMAAR";
    private const string AdminPassword = "123";

    public bool ValidateCredentials(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return false;
        }

        return username.Trim() == AdminUsername && password == AdminPassword;
    }
}
