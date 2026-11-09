using Core.Application.Contracts.Persistence;
using Core.Domain.Entities.Organization;
using Infrastructure.Persistence.Context;
namespace Infrastructure.Persistence.Repositories.HRManager;
public class DepartmentRepository(PersistenceContext context) 
    : GenericRepository<Department>(context), IDepartmentRepository
{
}
