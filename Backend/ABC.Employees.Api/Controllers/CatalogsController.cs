using ABC.Employees.Application.DTOs.Catalogs;
using ABC.Employees.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABC.Employees.Api.Controllers;

[AllowAnonymous]
[ApiController]
[Route("api/[controller]")]
public class CatalogsController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public CatalogsController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    /// <summary>
    /// Obtener lista de departamentos activos
    /// </summary>
    [HttpGet("departamentos")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DepartamentoDto>>> GetDepartamentos()
    {
        var departamentos = await _catalogService.GetDepartamentosAsync();
        return Ok(departamentos);
    }

    /// <summary>
    /// Obtener lista de cargos activos
    /// </summary>
    [HttpGet("cargos")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CargoDto>>> GetCargos()
    {
        var cargos = await _catalogService.GetCargosAsync();
        return Ok(cargos);
    }

    /// <summary>
    /// Obtener lista de AFPs activas
    /// </summary>
    [HttpGet("afps")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AFPDto>>> GetAFPs()
    {
        var afps = await _catalogService.GetAFPsAsync();
        return Ok(afps);
    }
}
