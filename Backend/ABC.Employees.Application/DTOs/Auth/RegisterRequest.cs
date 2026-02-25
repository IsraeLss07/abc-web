namespace ABC.Employees.Application.DTOs.Auth;

public class RegisterRequest
{
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string ConfirmPassword { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Dni { get; set; } = null!;
}
