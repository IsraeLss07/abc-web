namespace ABC.Employees.Application.DTOs.Empleado;

public class CreateEmpleadoRequest
{
    public string Dni { get; set; } = null!;
    public string Nombres { get; set; } = null!;
    public string Apellidos { get; set; } = null!;
    public DateOnly FechaNacimiento { get; set; }
    public DateOnly FechaIngreso { get; set; }
    public decimal Sueldo { get; set; }
    public string NombreDepartamento { get; set; } = null!;
    public string NombreCargo { get; set; } = null!;
    public string NombreAFP { get; set; } = null!;
}
