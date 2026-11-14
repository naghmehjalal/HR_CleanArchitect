using Core.Application.Contracts.Persistence;
using Core.Domain.Entities.Leaves;
using Core.Domain.Enums;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.HRManager;

public class LeaveRequestRepository(PersistenceContext context)
    : GenericRepository<LeaveRequest>(context), ILeaveRequestRepository
{
    public Task<bool> OverlapsAsync(
        Guid employeeId, DateOnly startDate, DateOnly endDate,
        Guid? excludeId = null, CancellationToken ct = default)
        => Context.LeaveRequests.AnyAsync(x =>
            x.EmployeeId == employeeId &&
            (excludeId == null || x.Id != excludeId) &&
            (x.Status == LeaveRequestStatus.Pending || x.Status == LeaveRequestStatus.Approved) &&
            x.StartDate <= endDate &&
            x.EndDate >= startDate, ct);

    public Task<LeaveRequest?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default)
        => Context.LeaveRequests
            .AsNoTracking()
            .Include(x => x.Employee)
            .Include(x => x.LeaveType)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<LeaveRequest>> GetAllWithDetailsAsync(
        CancellationToken ct = default)
        => await Context.LeaveRequests
            .AsNoTracking()
            .Include(x => x.Employee)
            .Include(x => x.LeaveType)
            .OrderByDescending(x => x.StartDate)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<LeaveRequest>> GetByEmployeeIdWithDetailsAsync(
        Guid employeeId, CancellationToken ct = default)
        => await Context.LeaveRequests
            .AsNoTracking()
            .Include(x => x.Employee)
            .Include(x => x.LeaveType)
            .Where(x => x.EmployeeId == employeeId)
            .OrderByDescending(x => x.StartDate)
            .ToListAsync(ct);
}