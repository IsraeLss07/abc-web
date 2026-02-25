using ABC.Employees.Application.Interfaces;
using ABC.Employees.Domain.Entities;
using ABC.Employees.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ABC.Employees.Infrastructure.Repositories;

public class AFPRepository : IAFPRepository
{
    private readonly ApplicationDbContext _context;

    public AFPRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Afp>> GetAllActiveAsync()
    {
        return await _context.Afp
            .Where(a => a.Estado)
            .OrderBy(a => a.Nombre)
            .ToListAsync();
    }
}
