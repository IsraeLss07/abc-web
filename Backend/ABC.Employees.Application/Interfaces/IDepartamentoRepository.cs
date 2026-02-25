using ABC.Employees.Domain.Entities;

namespace ABC.Employees.Application.Interfaces;

public interface IDepartamentoRepository
{
    Task<IEnumerable<Departamento>> GetAllActiveAsync();
}
