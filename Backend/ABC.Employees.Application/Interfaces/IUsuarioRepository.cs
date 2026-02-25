using ABC.Employees.Domain.Entities;

namespace ABC.Employees.Application.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByIdAsync(int id);
    Task<Usuario?> GetByUsernameAsync(string username);
    Task<Usuario?> GetByEmpleadoIdAsync(int empleadoId);
    Task<Usuario> CreateAsync(Usuario usuario);
    Task<Usuario> CreateWithEmailAndDniAsync(string username, string passwordHash, string email, string dni);
    Task<bool> ExistsUsernameAsync(string username);
    Task<bool> ExistsEmpleadoIdAsync(int empleadoId);
    Task<bool> ExistsEmailAsync(string email);
}
