using Core.Application.Contracts.Persistence;
using Core.Application.IServices.SecurityManager;
using Core.Domain.Entities.Leaves;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories.HRManager
{
    public class LeaveTypeRepository : GenericRepository<LeaveType>, ILeaveTypeRepository
    {
        public LeaveTypeRepository(PersistenceContext context, ICurrentUserService currentUserService) : base(context, currentUserService)
        {
        }
    }
}
