using Core.Domain.Entities.Leaves;

namespace Core.Application.Contracts.Persistence;

public interface ILeaveRequestRepository : IGenericRepository<LeaveRequest>
{
    Task<bool> OverlapsAsync(
        Guid employeeId, DateOnly startDate, DateOnly endDate,
        Guid? excludeId = null, CancellationToken ct = default);

    Task<LeaveRequest?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<LeaveRequest>> GetAllWithDetailsAsync(CancellationToken ct = default);

    Task<IReadOnlyList<LeaveRequest>> GetByEmployeeIdWithDetailsAsync(
        Guid employeeId, CancellationToken ct = default);
}