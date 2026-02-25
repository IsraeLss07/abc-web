using ABC.Employees.Application.Interfaces;
using ABC.Employees.Domain.Entities;
using ABC.Employees.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ABC.Employees.Infrastructure.Repositories;

public class DepartamentoRepository : IDepartamentoRepository
{
    private readonly ApplicationDbContext _context;

    public DepartamentoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Departamento>> GetAllActiveAsync()
    {
        return await _context.Departamento
            .Where(d => d.Estado)
            .OrderBy(d => d.Nombre)
            .ToListAsync();
    }
}
