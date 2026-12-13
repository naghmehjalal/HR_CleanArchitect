using Core.Domain.Entities.Employees;

namespace Core.Application.Contracts.Persistence;

public interface IEmployeeEducationRepository : IGenericRepository<EmployeeEducation>
{
    // For the response DTO (includes Degree and Education names)
    Task<EmployeeEducation?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EmployeeEducation>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default);

    // Duplicate check (same employee + degree + education); pass excludeId on Update
    Task<bool> ExistsAsync(Guid employeeId, Guid degreeId, Guid educationId, Guid? excludeId = null, CancellationToken cancellationToken = default);
}