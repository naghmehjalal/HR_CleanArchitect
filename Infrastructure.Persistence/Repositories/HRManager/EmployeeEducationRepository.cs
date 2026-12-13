using Core.Application.Contracts.Persistence;
using Core.Domain.Entities.Employees;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.HRManager
{
    public class EmployeeEducationRepository(PersistenceContext context) :
        GenericRepository<EmployeeEducation>(context), IEmployeeEducationRepository
    {
        public async Task<EmployeeEducation?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await Context.Set<EmployeeEducation>()
                .Include(x => x.Degree)
                .Include(x => x.Education)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyList<EmployeeEducation>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
        {
            return await Context.Set<EmployeeEducation>()
                .AsNoTracking()
                .Include(x => x.Degree)
                .Include(x => x.Education)
                .Where(x => x.EmployeeId == employeeId)
                .OrderByDescending(x => x.StartDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ExistsAsync(Guid employeeId, Guid degreeId, Guid educationId, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            return await Context.Set<EmployeeEducation>()
                .AnyAsync(x => x.EmployeeId == employeeId
                            && x.DegreeId == degreeId
                            && x.EducationId == educationId
                            && (excludeId == null || x.Id != excludeId),
                          cancellationToken);
        }
    }
}
