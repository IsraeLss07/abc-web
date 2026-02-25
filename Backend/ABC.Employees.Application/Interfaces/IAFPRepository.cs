using ABC.Employees.Domain.Entities;

namespace ABC.Employees.Application.Interfaces;

public interface IAFPRepository
{
    Task<IEnumerable<Afp>> GetAllActiveAsync();
}
