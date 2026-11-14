using Core.Domain.Entities.Leaves;

namespace Core.Application.Contracts.Persistence;

public interface ILeaveTypeRepository : IGenericRepository<LeaveType>
{
    Task<bool> NameExistsAsync(
        string name, Guid? excludeId = null, CancellationToken ct = default);

    Task<bool> HasLeaveRequestsAsync(Guid leaveTypeId, CancellationToken ct = default);
}