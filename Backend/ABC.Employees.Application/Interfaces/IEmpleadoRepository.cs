using ABC.Employees.Domain.Entities;

namespace ABC.Employees.Application.Interfaces;

public interface IEmpleadoRepository
{
    Task<(IEnumerable<Empleado> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize);
    
    Task<Empleado> CreateAsync(
        string dni,
        string nombres,
        string apellidos,
        DateOnly fechaNacimiento,
        DateOnly fechaIngreso,
        decimal sueldo,
        string nombreDepartamento,
        string nombreCargo,
        string nombreAFP);
    
    Task<Empleado> UpdateAsync(
        int id,
        string? dni,
        string? nombres,
        string? apellidos,
        DateOnly? fechaNacimiento,
        DateOnly? fechaIngreso,
        decimal? sueldo,
        string? nombreDepartamento,
        string? nombreCargo,
        string? nombreAFP);
    
    Task<bool> DeleteAsync(int id);
    
    Task<bool> ExistsDniAsync(string dni);
}
