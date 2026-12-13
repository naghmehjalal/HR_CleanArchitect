using Core.Application.Contracts.Persistence;
using Core.Domain.Entities.Organization;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.HRManager;

public class DepartmentRepository(PersistenceContext context)
    : GenericRepository<Department>(context), IDepartmentRepository
{
    public Task<bool> NameExistsAsync(string name, Guid? excludeId, CancellationToken ct = default)
        => Context.Departments.AnyAsync(
            d => d.Name == name && (excludeId == null || d.Id != excludeId), ct);

    public Task<bool> HasPositionsAsync(Guid departmentId, CancellationToken ct = default)
        => Context.Positions.AnyAsync(p => p.DepartmentId == departmentId, ct);

    public async Task<IReadOnlyList<Department>> SearchAsync(string term, int take, CancellationToken ct)
    {
        term = term.Trim();

        return await Context.Departments
            .AsNoTracking()
            .Where(d => d.Name.Contains(term))
            .OrderBy(d => d.Name)
            .Take(take)
            .ToListAsync(ct);
    }
}