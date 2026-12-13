using Core.Application.Contracts.Persistence;
using Core.Domain.Entities.Employees;
using Core.Domain.Entities.Qualifications;
using Infrastructure.Persistence.Context;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

public class EducationRepository(PersistenceContext context)
    : GenericRepository<Education>(context), IEducationRepository
{
    public Task<Education?> GetByIdWithDetailsAsync(
        Guid id, CancellationToken ct = default)
        => Context.Educations
            .Include(x => x.EmployeeEducations)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<Education>> GetAllWithDetailsAsync(
        CancellationToken ct = default)
        => await Context.Educations
            .AsNoTracking()
            .Include(x => x.EmployeeEducations)
                .ThenInclude(ee => ee.Degree)
            .Include(x => x.EmployeeEducations)
                .ThenInclude(ee => ee.Employee)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<EmployeeEducation>> GetByEmployeeIdWithDetailsAsync(
        Guid employeeId, CancellationToken ct = default)
        => await Context.Set<EmployeeEducation>()
            .AsNoTracking()
            .Include(x => x.Education)
            .Include(x => x.Degree)
            .Where(x => x.EmployeeId == employeeId)
            .OrderByDescending(x => x.StartDate)
            .ToListAsync(ct);

    // EducationRepository
    public Task<bool> ExistsAsync(
        string institute,
        string fieldOfStudy,
        CancellationToken cancellationToken,
        Guid? excludeId = null)
    {
        return Context.Educations.AnyAsync(
            x => x.Institute == institute
              && x.FieldOfStudy == fieldOfStudy
              && (excludeId == null || x.Id != excludeId),
            cancellationToken);
    }

    // EducationRepository
    public Task<bool> HasEmployeesAsync(Guid educationId, CancellationToken cancellationToken)
    {
        return Context.EmployeeEducations
            .AnyAsync(x => x.EducationId == educationId, cancellationToken);
    }
}