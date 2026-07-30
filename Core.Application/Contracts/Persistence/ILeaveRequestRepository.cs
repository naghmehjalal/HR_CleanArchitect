using Core.Domain.Entities.Leaves;
namespace Core.Application.Contracts.Persistence;

public interface ILeaveRequestRepository : IGenericRepository<LeaveRequest>
{
    Task CreateAsync(LeaveRequest leave, CancellationToken cancellationToken);
}
