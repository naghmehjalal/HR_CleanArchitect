using Core.Application.Contracts.Persistence;
using Core.Application.IServices.SecurityManager;
using Core.Domain.Entities.Employees;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories.HRManager
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(PersistenceContext context, ICurrentUserService currentUserService) 
            : base(context, currentUserService)
        {
        }
    }
}
