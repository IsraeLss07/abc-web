using ABC.Employees.Domain.Entities;

namespace ABC.Employees.Application.Interfaces;

public interface ICargoRepository
{
    Task<IEnumerable<Cargo>> GetAllActiveAsync();
}
