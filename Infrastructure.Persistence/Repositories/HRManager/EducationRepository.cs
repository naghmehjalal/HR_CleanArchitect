using Core.Application.Contracts.Persistence;
using Core.Domain.Entities.Qualifications;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.HRManager;

public class EducationRepository(PersistenceContext context)
    : GenericRepository<Education>(context), IEducationRepository
{
    public Task<Education?> GetByIdWithDetailsAsync(
        Guid id, CancellationToken ct = default)
        => Context.Educations
            .Include(x => x.Employee)
            .Include(x => x.Degree)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<Education>> GetAllWithDetailsAsync(
        CancellationToken ct = default)
        => await Context.Educations
            .AsNoTracking()
            .Include(x => x.Employee)
            .Include(x => x.Degree)
            .OrderBy(x => x.Employee.LastName)
            .ThenByDescending(x => x.StartDate)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Education>> GetByEmployeeIdWithDetailsAsync(
        Guid employeeId, CancellationToken ct = default)
        => await Context.Educations
            .AsNoTracking()
            .Include(x => x.Degree)
            .Include(x => x.Employee)
            .Where(x => x.EmployeeId == employeeId)
            .OrderByDescending(x => x.StartDate)
            .ToListAsync(ct);
}