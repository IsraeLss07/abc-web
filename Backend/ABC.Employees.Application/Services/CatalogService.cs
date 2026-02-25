using ABC.Employees.Application.DTOs.Catalogs;
using ABC.Employees.Application.Interfaces;

namespace ABC.Employees.Application.Services;

public class CatalogService : ICatalogService
{
    private readonly IDepartamentoRepository _departamentoRepository;
    private readonly ICargoRepository _cargoRepository;
    private readonly IAFPRepository _afpRepository;

    public CatalogService(
        IDepartamentoRepository departamentoRepository,
        ICargoRepository cargoRepository,
        IAFPRepository afpRepository)
    {
        _departamentoRepository = departamentoRepository;
        _cargoRepository = cargoRepository;
        _afpRepository = afpRepository;
    }

    public async Task<IEnumerable<DepartamentoDto>> GetDepartamentosAsync()
    {
        var departamentos = await _departamentoRepository.GetAllActiveAsync();
        
        return departamentos.Select(d => new DepartamentoDto
        {
            Id = d.Id,
            Nombre = d.Nombre,
            Descripcion = d.Descripcion
        });
    }

    public async Task<IEnumerable<CargoDto>> GetCargosAsync()
    {
        var cargos = await _cargoRepository.GetAllActiveAsync();
        
        return cargos.Select(c => new CargoDto
        {
            Id = c.Id,
            Nombre = c.Nombre,
            Descripcion = c.Descripcion
        });
    }

    public async Task<IEnumerable<AFPDto>> GetAFPsAsync()
    {
        var afps = await _afpRepository.GetAllActiveAsync();
        
        return afps.Select(a => new AFPDto
        {
            Id = a.Id,
            Nombre = a.Nombre,
            PorcentajeAporte = a.PorcentajeAporte
        });
    }
}
