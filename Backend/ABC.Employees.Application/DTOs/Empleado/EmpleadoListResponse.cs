namespace ABC.Employees.Application.DTOs.Empleado;

/// <summary>
/// DTO para listar empleados con información básica
/// </summary>
public class EmpleadoListResponse
{
    public int Id { get; set; }
    public string Dni { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string NombreCompleto => $"{Nombres} {Apellidos}";
    public string NombreDepartamento { get; set; } = string.Empty;
    public string NombreCargo { get; set; } = string.Empty;
    public string NombreAFP { get; set; } = string.Empty;
    public decimal Sueldo { get; set; }
    public bool Estado { get; set; }
}
