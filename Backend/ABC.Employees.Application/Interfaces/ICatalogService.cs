using ABC.Employees.Application.DTOs.Catalogs;

namespace ABC.Employees.Application.Interfaces;

public interface ICatalogService
{
    Task<IEnumerable<DepartamentoDto>> GetDepartamentosAsync();
    Task<IEnumerable<CargoDto>> GetCargosAsync();
    Task<IEnumerable<AFPDto>> GetAFPsAsync();
}
