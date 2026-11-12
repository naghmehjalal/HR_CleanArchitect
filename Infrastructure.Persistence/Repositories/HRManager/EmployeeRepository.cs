using Core.Application.Contracts.Persistence;
using Core.Domain.Entities.Employees;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.HRManager;
public class EmployeeRepository(PersistenceContext context)
    : GenericRepository<Employee>(context), IEmployeeRepository
{
    public Task<bool> EmailExistsAsync(string email, Guid? excludeId, CancellationToken ct = default)
        => Context.Employees.AnyAsync(
            e => e.Email == email && (excludeId == null || e.Id != excludeId), ct);

    public Task<Employee?> GetWithPositionsAsync(Guid id, CancellationToken ct = default)
        => Context.Employees
            .Include(e => e.EmployeePositions)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

    public void SetOriginalRowVersion(Employee employee, byte[] rowVersion)
        => Context.Entry(employee).Property(e => e.RowVersion).OriginalValue = rowVersion;

    public async Task<bool> HasDependenciesAsync(Guid employeeId, CancellationToken ct = default)
    => await Context.EmployeePositions.AnyAsync(p => p.EmployeeId == employeeId, ct)
       || await Context.LeaveRequests.AnyAsync(l => l.EmployeeId == employeeId, ct);
}