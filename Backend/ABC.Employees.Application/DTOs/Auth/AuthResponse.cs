namespace ABC.Employees.Application.DTOs.Auth;

public class AuthResponse
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Rol { get; set; } = null!;
    public EmpleadoInfo? Empleado { get; set; }
}

public class EmpleadoInfo
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = null!;
    public string Dni { get; set; } = null!;
    public string Departamento { get; set; } = null!;
    public string Cargo { get; set; } = null!;
}
