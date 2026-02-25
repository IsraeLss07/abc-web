using ABC.Employees.Application.DTOs.Auth;
using ABC.Employees.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ABC.Employees.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IJwtService _jwtService;
    private readonly IValidator<RegisterRequest> _registerValidator;        //Validar los datos de entrada antes de procesarlos
    private readonly IValidator<LoginRequest> _loginValidator;              

    public AuthController(
        IAuthService authService,
        IJwtService jwtService,
        IValidator<RegisterRequest> registerValidator,
        IValidator<LoginRequest> loginValidator)
    {
        _authService = authService;
        _jwtService = jwtService;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
    }

    /// Registrar un nuevo usuario
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]

    /// Validacion con FluentValidation para asegurar que los datos de entrada sean correctos antes de llamar al servicio de registro. 
    /// Manejo de errores por capa 
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        // Validar el request
        var validationResult = await _registerValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return BadRequest(new
            {
                message = "Errores de validación",
                errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage })
            });
        }

        try
        {
            var response = await _authService.RegisterAsync(request);
            return CreatedAtAction(nameof(GetCurrentUser), new { }, response);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// Iniciar sesión y establecer cookie HttpOnly con el token
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        // Validar el request
        var validationResult = await _loginValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return BadRequest(new
            {
                message = "Errores de validación",
                errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage })
            });
        }

        try
        {
            var response = await _authService.LoginAsync(request);

            // Generar el token JWT
            var token = _jwtService.GenerateToken(response.Id, response.Username, response.Rol);

            // Configurar cookie HttpOnly
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,                    // No accesible desde JavaScript (protección XSS)
                Secure = false,                     // Solo HTTPS en producción (cambiar a true)
                SameSite = SameSiteMode.Strict,     // Protección CSRF
                Expires = DateTimeOffset.UtcNow.AddHours(1) // Mismo tiempo que el token
            };

            // Establecer la cookie
            Response.Cookies.Append("accessToken", token, cookieOptions);

            // Retornar los datos del usuario (sin el token en el body)
            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// Obtener información del usuario actual autenticado
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> GetCurrentUser()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized(new { message = "Token inválido" });
        }

        var response = await _authService.GetCurrentUserAsync(userId);
        if (response == null)
        {
            return Unauthorized(new { message = "Usuario no encontrado" });
        }

        return Ok(response);
    }

    
    /// Cerrar sesión y eliminar la cookie
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Logout()
    {
        // Eliminar la cookie estableciendo su expiración en el pasado
        Response.Cookies.Delete("accessToken");

        return Ok(new { message = "Sesión cerrada exitosamente" });
    }

    /// Verificar si el usuario está autenticado
    [AllowAnonymous]
    [HttpGet("check")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult CheckAuth()
    {
        var token = Request.Cookies["accessToken"];
        
        if (string.IsNullOrEmpty(token))
        {
            return Ok(new { isAuthenticated = false });
        }

        var userId = _jwtService.GetUserIdFromToken(token);
        
        return Ok(new { isAuthenticated = userId.HasValue });
    }
}
