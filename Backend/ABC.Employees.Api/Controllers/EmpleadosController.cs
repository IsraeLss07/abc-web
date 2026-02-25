using ABC.Employees.Application.DTOs.Common;
using ABC.Employees.Application.DTOs.Empleado;
using ABC.Employees.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABC.Employees.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EmpleadosController : ControllerBase
{
    private readonly IEmpleadoService _empleadoService;
    private readonly IValidator<CreateEmpleadoRequest> _createValidator;
    private readonly IValidator<UpdateEmpleadoRequest> _updateValidator;

    public EmpleadosController(
        IEmpleadoService empleadoService,
        IValidator<CreateEmpleadoRequest> createValidator,
        IValidator<UpdateEmpleadoRequest> updateValidator)
    {
        _empleadoService = empleadoService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>
    /// Obtener lista paginada de empleados
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<EmpleadoListResponse>>> GetEmpleados(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var empleados = await _empleadoService.GetPagedEmpleadosAsync(pageNumber, pageSize);
        return Ok(empleados);
    }

    /// <summary>
    /// Crear un nuevo empleado
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EmpleadoResponse>> CreateEmpleado([FromBody] CreateEmpleadoRequest request)
    {
        // Validar el request
        var validationResult = await _createValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return BadRequest(new
            {
                message = "Errores de validación",
                errors = validationResult.Errors.Select(e => new 
                { 
                    field = e.PropertyName, 
                    message = e.ErrorMessage 
                })
            });
        }

        try
        {
            var empleado = await _empleadoService.CreateEmpleadoAsync(request);
            return CreatedAtAction(nameof(CreateEmpleado), new { id = empleado.Id }, empleado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new 
            { 
                message = "Error al crear el empleado", 
                detail = ex.Message 
            });
        }
    }

    /// <summary>
    /// Actualizar un empleado
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmpleadoResponse>> UpdateEmpleado(int id, [FromBody] UpdateEmpleadoRequest request)
    {
        // Validar el request
        var validationResult = await _updateValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return BadRequest(new
            {
                message = "Errores de validación",
                errors = validationResult.Errors.Select(e => new 
                { 
                    field = e.PropertyName, 
                    message = e.ErrorMessage 
                })
            });
        }

        try
        {
            var empleado = await _empleadoService.UpdateEmpleadoAsync(id, request);
            return Ok(empleado);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new 
            { 
                message = "Error al actualizar el empleado", 
                detail = ex.Message 
            });
        }
    }

    /// <summary>
    /// Eliminar un empleado
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteEmpleado(int id)
    {
        try
        {
            var result = await _empleadoService.DeleteEmpleadoAsync(id);
            
            if (!result)
            {
                return NotFound(new { message = "No se encontró el empleado o no se pudo eliminar" });
            }

            return Ok(new { message = "Empleado eliminado correctamente" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new 
            { 
                message = "Error al eliminar el empleado", 
                detail = ex.Message 
            });
        }
    }
}
