namespace ABC.Employees.Application.DTOs.Empleado;

public class EmpleadoResponse
{
    public int Id { get; set; }
    public string Dni { get; set; } = null!;
    public string Nombres { get; set; } = null!;
    public string Apellidos { get; set; } = null!;
    public string NombreCompleto { get; set; } = null!;
    public DateOnly FechaNacimiento { get; set; }
    public DateOnly FechaIngreso { get; set; }
    public decimal Sueldo { get; set; }
    public bool Estado { get; set; }
    
    // Datos del departamento
    public int DepartamentoId { get; set; }
    public string NombreDepartamento { get; set; } = null!;
    
    // Datos del cargo
    public int CargoId { get; set; }
    public string NombreCargo { get; set; } = null!;
    
    // Datos de AFP
    public int AFPId { get; set; }
    public string NombreAFP { get; set; } = null!;
    public decimal PorcentajeAporteAFP { get; set; }
}
