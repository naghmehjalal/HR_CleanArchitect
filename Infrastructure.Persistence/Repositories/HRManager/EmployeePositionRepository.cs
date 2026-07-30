using Core.Application.Contracts.Persistence;
using Core.Application.IServices.SecurityManager;
using Core.Domain.Entities.Employees;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories.HRManager
{
    public class EmployeePositionRepository : GenericRepository<EmployeePosition>, IEmployeePositionRepository
    {
        public EmployeePositionRepository(PersistenceContext context, ICurrentUserService currentUserService) 
            : base(context, currentUserService)
        {
        }
    }
}
