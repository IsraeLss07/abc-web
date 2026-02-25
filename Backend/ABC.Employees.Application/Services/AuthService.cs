using ABC.Employees.Application.DTOs.Auth;
using ABC.Employees.Application.Interfaces;
using ABC.Employees.Domain.Entities;

namespace ABC.Employees.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;

    public AuthService(
        IUsuarioRepository usuarioRepository, 
        IJwtService jwtService,
        IPasswordHasher passwordHasher)
    {
        _usuarioRepository = usuarioRepository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    //Validaciones de negocio:
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // Validar que el email no exista
        if (await _usuarioRepository.ExistsEmailAsync(request.Email))
        {
            throw new InvalidOperationException("El correo electrónico ya está registrado");
        }

        // Validar que el username no exista
        if (await _usuarioRepository.ExistsUsernameAsync(request.Username))
        {
            throw new InvalidOperationException("El nombre de usuario ya está en uso");
        }

        // Hashear la contraseña
        var passwordHash = _passwordHasher.HashPassword(request.Password);

        // Crear el usuario mediante stored procedure (busca empleado por DNI internamente)
        var usuarioCreado = await _usuarioRepository.CreateWithEmailAndDniAsync(
            request.Username,
            passwordHash,
            request.Email,
            request.Dni
        );

        return MapToAuthResponse(usuarioCreado);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        // Buscar el usuario por username
        var usuario = await _usuarioRepository.GetByUsernameAsync(request.Username);

        if (usuario == null)
        {
            throw new UnauthorizedAccessException("Credenciales inválidas");
        }

        // Verificar que el usuario esté activo
        if (!usuario.Estado)
        {
            throw new UnauthorizedAccessException("Usuario inactivo");
        }

        // Verificar la contraseña
        if (!_passwordHasher.VerifyPassword(request.Password, usuario.PasswordHash))
        {
            throw new UnauthorizedAccessException("Credenciales inválidas");
        }

        return MapToAuthResponse(usuario);
    }

    public async Task<AuthResponse?> GetCurrentUserAsync(int userId)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(userId);

        if (usuario == null || !usuario.Estado)
        {
            return null;
        }

        return MapToAuthResponse(usuario);
    }

    private AuthResponse MapToAuthResponse(Usuario usuario)
    {
        return new AuthResponse
        {
            Id = usuario.Id,
            Username = usuario.Username,
            Rol = usuario.Rol.Nombre,
            Empleado = usuario.Empleado != null ? new EmpleadoInfo
            {
                Id = usuario.Empleado.Id,
                NombreCompleto = $"{usuario.Empleado.Nombres} {usuario.Empleado.Apellidos}",
                Dni = usuario.Empleado.Dni,
                Departamento = usuario.Empleado.Departamento.Nombre,
                Cargo = usuario.Empleado.Cargo.Nombre
            } : null
        };
    }
}
