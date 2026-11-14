using Core.Application.Contracts.Persistence;
using Core.Domain.Entities.Leaves;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Persistence.Repositories.HRManager;
public class LeaveTypeRepository(PersistenceContext context)
    : GenericRepository<LeaveType>(context), ILeaveTypeRepository
{
    public Task<bool> NameExistsAsync(
        string name, Guid? excludeId = null, CancellationToken ct = default)
        => Context.LeaveTypes.AnyAsync(x =>
            x.Name == name &&
            (excludeId == null || x.Id != excludeId), ct);

    public Task<bool> HasLeaveRequestsAsync(Guid leaveTypeId, CancellationToken ct = default)
        => Context.LeaveRequests.AnyAsync(x => x.LeaveTypeId == leaveTypeId, ct);
}