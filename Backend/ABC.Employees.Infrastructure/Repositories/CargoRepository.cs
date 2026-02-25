using ABC.Employees.Application.Interfaces;
using ABC.Employees.Domain.Entities;
using ABC.Employees.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ABC.Employees.Infrastructure.Repositories;

public class CargoRepository : ICargoRepository
{
    private readonly ApplicationDbContext _context;

    public CargoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Cargo>> GetAllActiveAsync()
    {
        return await _context.Cargo
            .Where(c => c.Estado)
            .OrderBy(c => c.Nombre)
            .ToListAsync();
    }
}
