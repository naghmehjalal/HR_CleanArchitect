using Core.Application.Contracts.Persistence;
using Core.Domain.Entities.Employees;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories.HRManager;
public class EmployeePositionRepository(PersistenceContext context)
    : GenericRepository<EmployeePosition>(context), IEmployeePositionRepository
{
}
