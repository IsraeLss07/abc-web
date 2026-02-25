using ABC.Employees.Application.DTOs.Common;
using ABC.Employees.Application.DTOs.Empleado;
using ABC.Employees.Application.Interfaces;

namespace ABC.Employees.Application.Services;

public class EmpleadoService : IEmpleadoService
{
    private readonly IEmpleadoRepository _empleadoRepository;

    public EmpleadoService(IEmpleadoRepository empleadoRepository)
    {
        _empleadoRepository = empleadoRepository;
    }

    public async Task<EmpleadoResponse> CreateEmpleadoAsync(CreateEmpleadoRequest request)
    {
        // Validar que el DNI no exista
        if (await _empleadoRepository.ExistsDniAsync(request.Dni))
        {
            throw new InvalidOperationException("Ya existe un empleado con este DNI");
        }

        // Crear el empleado mediante el stored procedure
        var empleado = await _empleadoRepository.CreateAsync(
            request.Dni,
            request.Nombres,
            request.Apellidos,
            request.FechaNacimiento,
            request.FechaIngreso,
            request.Sueldo,
            request.NombreDepartamento,
            request.NombreCargo,
            request.NombreAFP
        );

        // Mapear a EmpleadoResponse
        return new EmpleadoResponse
        {
            Id = empleado.Id,
            Dni = empleado.Dni,
            Nombres = empleado.Nombres,
            Apellidos = empleado.Apellidos,
            NombreCompleto = $"{empleado.Nombres} {empleado.Apellidos}",
            FechaNacimiento = empleado.FechaNacimiento,
            FechaIngreso = empleado.FechaIngreso,
            Sueldo = empleado.Sueldo,
            Estado = empleado.Estado,
            DepartamentoId = empleado.DepartamentoId,
            NombreDepartamento = empleado.Departamento.Nombre,
            CargoId = empleado.CargoId,
            NombreCargo = empleado.Cargo.Nombre,
            AFPId = empleado.Afpid ?? 0,
            NombreAFP = empleado.Afp?.Nombre ?? string.Empty,
            PorcentajeAporteAFP = empleado.Afp?.PorcentajeAporte ?? 0
        };
    }

    public async Task<PagedResponse<EmpleadoListResponse>> GetPagedEmpleadosAsync(int pageNumber, int pageSize)
    {
        var (empleados, totalCount) = await _empleadoRepository.GetPagedAsync(pageNumber, pageSize);
        
        var items = empleados.Select(e => new EmpleadoListResponse
        {
            Id = e.Id,
            Dni = e.Dni,
            Nombres = e.Nombres,
            Apellidos = e.Apellidos,
            NombreDepartamento = e.Departamento?.Nombre ?? string.Empty,
            NombreCargo = e.Cargo?.Nombre ?? string.Empty,
            NombreAFP = e.Afp?.Nombre ?? string.Empty,
            Sueldo = e.Sueldo,
            Estado = e.Estado
        }).ToList();

        return new PagedResponse<EmpleadoListResponse>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<EmpleadoResponse> UpdateEmpleadoAsync(int id, UpdateEmpleadoRequest request)
    {
        // Actualizar el empleado mediante el stored procedure
        var empleado = await _empleadoRepository.UpdateAsync(
            id,
            request.Dni,
            request.Nombres,
            request.Apellidos,
            request.FechaNacimiento,
            request.FechaIngreso,
            request.Sueldo,
            request.NombreDepartamento,
            request.NombreCargo,
            request.NombreAFP
        );

        // Mapear a EmpleadoResponse
        return new EmpleadoResponse
        {
            Id = empleado.Id,
            Dni = empleado.Dni,
            Nombres = empleado.Nombres,
            Apellidos = empleado.Apellidos,
            NombreCompleto = $"{empleado.Nombres} {empleado.Apellidos}",
            FechaNacimiento = empleado.FechaNacimiento,
            FechaIngreso = empleado.FechaIngreso,
            Sueldo = empleado.Sueldo,
            Estado = empleado.Estado,
            DepartamentoId = empleado.DepartamentoId,
            NombreDepartamento = empleado.Departamento.Nombre,
            CargoId = empleado.CargoId,
            NombreCargo = empleado.Cargo.Nombre,
            AFPId = empleado.Afpid ?? 0,
            NombreAFP = empleado.Afp?.Nombre ?? string.Empty,
            PorcentajeAporteAFP = empleado.Afp?.PorcentajeAporte ?? 0
        };
    }

    public async Task<bool> DeleteEmpleadoAsync(int id)
    {
        return await _empleadoRepository.DeleteAsync(id);
    }
}
