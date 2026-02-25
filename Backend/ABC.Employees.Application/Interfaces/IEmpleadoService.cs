using ABC.Employees.Application.DTOs.Common;
using ABC.Employees.Application.DTOs.Empleado;

namespace ABC.Employees.Application.Interfaces;

public interface IEmpleadoService
{
    Task<PagedResponse<EmpleadoListResponse>> GetPagedEmpleadosAsync(int pageNumber, int pageSize);
    Task<EmpleadoResponse> CreateEmpleadoAsync(CreateEmpleadoRequest request);
    Task<EmpleadoResponse> UpdateEmpleadoAsync(int id, UpdateEmpleadoRequest request);
    Task<bool> DeleteEmpleadoAsync(int id);
}
