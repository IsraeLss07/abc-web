using ABC.Employees.Application.Interfaces;
using ABC.Employees.Domain.Entities;
using ABC.Employees.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ABC.Employees.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly ApplicationDbContext _context;

    public UsuarioRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> GetByIdAsync(int id)
    {
        return await _context.Usuario
            .Include(u => u.Empleado)
                .ThenInclude(e => e.Departamento)
            .Include(u => u.Empleado)
                .ThenInclude(e => e.Cargo)
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<Usuario?> GetByUsernameAsync(string username)
    {
        return await _context.Usuario
            .Include(u => u.Empleado)
                .ThenInclude(e => e.Departamento)
            .Include(u => u.Empleado)
                .ThenInclude(e => e.Cargo)
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<Usuario?> GetByEmpleadoIdAsync(int empleadoId)
    {
        return await _context.Usuario
            .Include(u => u.Empleado)
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.EmpleadoId == empleadoId);
    }

    public async Task<Usuario> CreateAsync(Usuario usuario)
    {
        _context.Usuario.Add(usuario);
        await _context.SaveChangesAsync();
        return usuario;
    }

    public async Task<Usuario> CreateWithEmailAndDniAsync(string username, string passwordHash, string email, string dni)
    {
        // Ejecutar el stored procedure para registrar el usuario
        var usernameParam = new SqlParameter("@Username", username);
        var passwordHashParam = new SqlParameter("@PasswordHash", passwordHash);
        var correoParam = new SqlParameter("@Correo", email);
        var dniParam = new SqlParameter("@Dni", dni);

        var sql = @"EXEC sp_RegistrarUsuario 
                    @Username, 
                    @PasswordHash, 
                    @Correo, 
                    @Dni";

        // Ejecutar el SP y obtener el resultado
        var connection = _context.Database.GetDbConnection();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add(usernameParam);
        command.Parameters.Add(passwordHashParam);
        command.Parameters.Add(correoParam);
        command.Parameters.Add(dniParam);

        using var reader = await command.ExecuteReaderAsync();
        
        if (!await reader.ReadAsync())
        {
            throw new InvalidOperationException("Error al crear el usuario mediante stored procedure");
        }

        // Mapear el resultado del SP a la entidad Usuario
        var usuarioCreado = new Usuario
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Username = reader.GetString(reader.GetOrdinal("Username")),
            PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
            Correo = reader.IsDBNull(reader.GetOrdinal("Correo")) ? null : reader.GetString(reader.GetOrdinal("Correo")),
            EmpleadoId = reader.IsDBNull(reader.GetOrdinal("EmpleadoId")) ? null : reader.GetInt32(reader.GetOrdinal("EmpleadoId")),
            RolId = reader.GetInt32(reader.GetOrdinal("RolId")),
            Estado = reader.GetBoolean(reader.GetOrdinal("Estado")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
            UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
            
            // Mapear la entidad Rol (siempre existe)
            Rol = new Rol
            {
                Id = reader.GetInt32(reader.GetOrdinal("Rol_Id")),
                Nombre = reader.GetString(reader.GetOrdinal("Rol_Nombre")),
                Descripcion = reader.IsDBNull(reader.GetOrdinal("Rol_Descripcion")) ? null : reader.GetString(reader.GetOrdinal("Rol_Descripcion"))
            }
        };

        // Mapear el Empleado solo si existe (EmpleadoId no es NULL)
        if (!reader.IsDBNull(reader.GetOrdinal("Empleado_Id")))
        {
            usuarioCreado.Empleado = new Empleado
            {
                Id = reader.GetInt32(reader.GetOrdinal("Empleado_Id")),
                Dni = reader.GetString(reader.GetOrdinal("Empleado_Dni")),
                Nombres = reader.GetString(reader.GetOrdinal("Empleado_Nombres")),
                Apellidos = reader.GetString(reader.GetOrdinal("Empleado_Apellidos")),
                DepartamentoId = reader.GetInt32(reader.GetOrdinal("Empleado_DepartamentoId")),
                CargoId = reader.GetInt32(reader.GetOrdinal("Empleado_CargoId")),
                Estado = reader.GetBoolean(reader.GetOrdinal("Empleado_Estado")),
                
                // Mapear Departamento del empleado
                Departamento = new Departamento
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Departamento_Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Departamento_Nombre")),
                    Descripcion = reader.IsDBNull(reader.GetOrdinal("Departamento_Descripcion")) ? null : reader.GetString(reader.GetOrdinal("Departamento_Descripcion")),
                    Estado = reader.GetBoolean(reader.GetOrdinal("Departamento_Estado"))
                },
                
                // Mapear Cargo del empleado
                Cargo = new Cargo
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Cargo_Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Cargo_Nombre")),
                    Descripcion = reader.IsDBNull(reader.GetOrdinal("Cargo_Descripcion")) ? null : reader.GetString(reader.GetOrdinal("Cargo_Descripcion")),
                    Estado = reader.GetBoolean(reader.GetOrdinal("Cargo_Estado"))
                }
            };
        }

        await connection.CloseAsync();

        return usuarioCreado;
    }

    public async Task<bool> ExistsUsernameAsync(string username)
    {
        return await _context.Usuario.AnyAsync(u => u.Username == username);
    }

    public async Task<bool> ExistsEmpleadoIdAsync(int empleadoId)
    {
        return await _context.Usuario.AnyAsync(u => u.EmpleadoId == empleadoId);
    }

    public async Task<bool> ExistsEmailAsync(string email)
    {
        return await _context.Usuario.AnyAsync(u => u.Correo == email);
    }
}
