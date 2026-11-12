using Core.Domain.Entities.Employees;
namespace Core.Application.Contracts.Persistence;
public interface IEmployeeRepository 
    : IGenericRepository<Employee>, IConcurrencyRepository<Employee>
{
    Task<bool> EmailExistsAsync(string email, Guid? excludeId, CancellationToken ct = default);
    Task<Employee?> GetWithPositionsAsync(Guid id, CancellationToken ct = default);
    Task<bool> HasDependenciesAsync(Guid employeeId, CancellationToken ct = default);
}


