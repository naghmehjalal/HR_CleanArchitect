using Core.Application.Contracts.Persistence;
using Core.Domain.Entities.Leaves;
using Infrastructure.Persistence.Context;
namespace Infrastructure.Persistence.Repositories.HRManager;

public class LeaveTypeRepository(PersistenceContext context)
    : GenericRepository<LeaveType>(context), ILeaveTypeRepository
{
}
