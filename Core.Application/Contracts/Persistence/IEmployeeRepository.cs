using Core.Domain.Entities.Employees;

namespace Core.Application.Contracts.Persistence
{
    public interface IEmployeeRepository : IGenericRepository<Employee>
    {
    }
}
