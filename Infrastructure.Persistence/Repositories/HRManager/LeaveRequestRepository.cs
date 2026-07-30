using Core.Application.Contracts.Persistence;
using Core.Application.IServices.SecurityManager;
using Core.Domain.Entities.Leave_Management;
using Infrastructure.Persistence.Context;
namespace Infrastructure.Persistence.Repositories.HRManager;
public class LeaveRequestRepository : GenericRepository<LeaveRequest>, ILeaveRequestRepository
{
    public LeaveRequestRepository(PersistenceContext context, ICurrentUserService currentUserService) 
        : base(context, currentUserService)
    {
    }
}
