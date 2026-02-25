using ABC.Employees.Application.Interfaces;
using ABC.Employees.Domain.Entities;
using ABC.Employees.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ABC.Employees.Infrastructure.Repositories;

public class EmpleadoRepository : IEmpleadoRepository
{
    private readonly ApplicationDbContext _context;

    public EmpleadoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Empleado> CreateAsync(
        string dni,
        string nombres,
        string apellidos,
        DateOnly fechaNacimiento,
        DateOnly fechaIngreso,
        decimal sueldo,
        string nombreDepartamento,
        string nombreCargo,
        string nombreAFP)
    {
        // Crear los parámetros para el stored procedure
        var dniParam = new SqlParameter("@Dni", dni);
        var nombresParam = new SqlParameter("@Nombres", nombres);
        var apellidosParam = new SqlParameter("@Apellidos", apellidos);
        var fechaNacimientoParam = new SqlParameter("@FechaNacimiento", fechaNacimiento);
        var fechaIngresoParam = new SqlParameter("@FechaIngreso", fechaIngreso);
        var sueldoParam = new SqlParameter("@Sueldo", sueldo);
        var nombreDepartamentoParam = new SqlParameter("@NombreDepartamento", nombreDepartamento);
        var nombreCargoParam = new SqlParameter("@NombreCargo", nombreCargo);
        var nombreAFPParam = new SqlParameter("@NombreAFP", nombreAFP);

        var sql = @"EXEC sp_CrearEmpleado 
                    @Dni, 
                    @Nombres, 
                    @Apellidos, 
                    @FechaNacimiento, 
                    @FechaIngreso, 
                    @Sueldo, 
                    @NombreDepartamento, 
                    @NombreCargo, 
                    @NombreAFP";

        // Ejecutar el SP y obtener el resultado
        var connection = _context.Database.GetDbConnection();
        await connection.OpenAsync();

        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.Add(dniParam);
            command.Parameters.Add(nombresParam);
            command.Parameters.Add(apellidosParam);
            command.Parameters.Add(fechaNacimientoParam);
            command.Parameters.Add(fechaIngresoParam);
            command.Parameters.Add(sueldoParam);
            command.Parameters.Add(nombreDepartamentoParam);
            command.Parameters.Add(nombreCargoParam);
            command.Parameters.Add(nombreAFPParam);

            using var reader = await command.ExecuteReaderAsync();
            
            if (!await reader.ReadAsync())
            {
                throw new InvalidOperationException("Error al crear el empleado mediante stored procedure");
            }

            // Mapear el resultado del SP a la entidad Empleado
            var empleado = new Empleado
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Dni = reader.GetString(reader.GetOrdinal("Dni")),
                Nombres = reader.GetString(reader.GetOrdinal("Nombres")),
                Apellidos = reader.GetString(reader.GetOrdinal("Apellidos")),
                FechaNacimiento = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("FechaNacimiento"))),
                FechaIngreso = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("FechaIngreso"))),
                Sueldo = reader.GetDecimal(reader.GetOrdinal("Sueldo")),
                DepartamentoId = reader.GetInt32(reader.GetOrdinal("DepartamentoId")),
                CargoId = reader.GetInt32(reader.GetOrdinal("CargoId")),
                Afpid = reader.GetInt32(reader.GetOrdinal("AFPId")),
                Estado = reader.GetBoolean(reader.GetOrdinal("Estado")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) 
                    ? null 
                    : reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
                
                // Mapear Departamento
                Departamento = new Departamento
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Departamento_Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Departamento_Nombre")),
                    Descripcion = reader.IsDBNull(reader.GetOrdinal("Departamento_Descripcion")) 
                        ? null 
                        : reader.GetString(reader.GetOrdinal("Departamento_Descripcion")),
                    Estado = reader.GetBoolean(reader.GetOrdinal("Departamento_Estado"))
                },
                
                // Mapear Cargo
                Cargo = new Cargo
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Cargo_Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Cargo_Nombre")),
                    Descripcion = reader.IsDBNull(reader.GetOrdinal("Cargo_Descripcion")) 
                        ? null 
                        : reader.GetString(reader.GetOrdinal("Cargo_Descripcion")),
                    Estado = reader.GetBoolean(reader.GetOrdinal("Cargo_Estado"))
                },
                
                // Mapear AFP
                Afp = new Afp
                {
                    Id = reader.GetInt32(reader.GetOrdinal("AFP_Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("AFP_Nombre")),
                    PorcentajeAporte = reader.GetDecimal(reader.GetOrdinal("AFP_PorcentajeAporte")),
                    Estado = reader.GetBoolean(reader.GetOrdinal("AFP_Estado"))
                }
            };

            return empleado;
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<bool> ExistsDniAsync(string dni)
    {
        return await _context.Empleado.AnyAsync(e => e.Dni == dni);
    }

    public async Task<Empleado> UpdateAsync(
        int id,
        string? dni,
        string? nombres,
        string? apellidos,
        DateOnly? fechaNacimiento,
        DateOnly? fechaIngreso,
        decimal? sueldo,
        string? nombreDepartamento,
        string? nombreCargo,
        string? nombreAFP)
    {
        var connection = _context.Database.GetDbConnection();
        await connection.OpenAsync();

        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = "sp_ActualizarEmpleado";
            command.CommandType = System.Data.CommandType.StoredProcedure;

            // Parámetros (pueden ser NULL)
            command.Parameters.Add(new SqlParameter("@EmpleadoId", id));
            command.Parameters.Add(new SqlParameter("@Dni", (object?)dni ?? DBNull.Value));
            command.Parameters.Add(new SqlParameter("@Nombres", (object?)nombres ?? DBNull.Value));
            command.Parameters.Add(new SqlParameter("@Apellidos", (object?)apellidos ?? DBNull.Value));
            command.Parameters.Add(new SqlParameter("@FechaNacimiento", fechaNacimiento.HasValue ? fechaNacimiento.Value : DBNull.Value));
            command.Parameters.Add(new SqlParameter("@FechaIngreso", fechaIngreso.HasValue ? fechaIngreso.Value : DBNull.Value));
            command.Parameters.Add(new SqlParameter("@Sueldo", sueldo.HasValue ? sueldo.Value : DBNull.Value));
            command.Parameters.Add(new SqlParameter("@NombreDepartamento", (object?)nombreDepartamento ?? DBNull.Value));
            command.Parameters.Add(new SqlParameter("@NombreCargo", (object?)nombreCargo ?? DBNull.Value));
            command.Parameters.Add(new SqlParameter("@NombreAFP", (object?)nombreAFP ?? DBNull.Value));

            using var reader = await command.ExecuteReaderAsync();
            
            if (!await reader.ReadAsync())
            {
                throw new InvalidOperationException("No se pudo actualizar el empleado");
            }

            // Mapear el resultado
            var empleado = new Empleado
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Dni = reader.GetString(reader.GetOrdinal("Dni")),
                Nombres = reader.GetString(reader.GetOrdinal("Nombres")),
                Apellidos = reader.GetString(reader.GetOrdinal("Apellidos")),
                FechaNacimiento = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("FechaNacimiento"))),
                FechaIngreso = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("FechaIngreso"))),
                Sueldo = reader.GetDecimal(reader.GetOrdinal("Sueldo")),
                DepartamentoId = reader.GetInt32(reader.GetOrdinal("DepartamentoId")),
                CargoId = reader.GetInt32(reader.GetOrdinal("CargoId")),
                Afpid = reader.IsDBNull(reader.GetOrdinal("AFPId")) ? null : reader.GetInt32(reader.GetOrdinal("AFPId")),
                Estado = reader.GetBoolean(reader.GetOrdinal("Estado")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
                Departamento = new Departamento
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Departamento_Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Departamento_Nombre")),
                    Descripcion = reader.IsDBNull(reader.GetOrdinal("Departamento_Descripcion")) ? null : reader.GetString(reader.GetOrdinal("Departamento_Descripcion")),
                    Estado = reader.GetBoolean(reader.GetOrdinal("Departamento_Estado"))
                },
                Cargo = new Cargo
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Cargo_Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Cargo_Nombre")),
                    Descripcion = reader.IsDBNull(reader.GetOrdinal("Cargo_Descripcion")) ? null : reader.GetString(reader.GetOrdinal("Cargo_Descripcion")),
                    Estado = reader.GetBoolean(reader.GetOrdinal("Cargo_Estado"))
                },
                Afp = reader.IsDBNull(reader.GetOrdinal("AFP_Id")) ? null : new Afp
                {
                    Id = reader.GetInt32(reader.GetOrdinal("AFP_Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("AFP_Nombre")),
                    PorcentajeAporte = reader.GetDecimal(reader.GetOrdinal("AFP_PorcentajeAporte")),
                    Estado = reader.GetBoolean(reader.GetOrdinal("AFP_Estado"))
                }
            };

            return empleado;
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var connection = _context.Database.GetDbConnection();
        await connection.OpenAsync();

        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = "sp_EliminarEmpleado";
            command.CommandType = System.Data.CommandType.StoredProcedure;

            var idParam = new SqlParameter("@EmpleadoId", id);
            command.Parameters.Add(idParam);

            await command.ExecuteNonQueryAsync();
            return true;
        }
        catch (SqlException)
        {
            return false;
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    public async Task<(IEnumerable<Empleado> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize)
    {
        var query = _context.Empleado
            .Include(e => e.Departamento)
            .Include(e => e.Cargo)
            .Include(e => e.Afp)
            .OrderBy(e => e.Nombres)
            .ThenBy(e => e.Apellidos);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}
