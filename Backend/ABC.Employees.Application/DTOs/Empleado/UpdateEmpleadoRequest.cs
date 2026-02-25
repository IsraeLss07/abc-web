namespace ABC.Employees.Application.DTOs.Empleado;

/// <summary>
/// DTO para actualizar un empleado (todos los campos son opcionales)
/// </summary>
public class UpdateEmpleadoRequest
{
    public string? Dni { get; set; }
    public string? Nombres { get; set; }
    public string? Apellidos { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    public DateOnly? FechaIngreso { get; set; }
    public decimal? Sueldo { get; set; }
    public string? NombreDepartamento { get; set; }
    public string? NombreCargo { get; set; }
    public string? NombreAFP { get; set; }
}
