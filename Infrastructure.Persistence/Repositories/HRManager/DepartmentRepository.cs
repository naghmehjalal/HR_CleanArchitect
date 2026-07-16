using Core.Application.Contracts.Persistence;
using Core.Application.IServices.SecurityManager;
using Core.Domain.Entities.Organization;
using Infrastructure.Persistence.Context;
namespace Infrastructure.Persistence.Repositories.HRManager;
public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
{
    public DepartmentRepository(PersistenceContext context, ICurrentUserService currentUserService) 
        : base(context, currentUserService)
    {
    }
}
