using Core.Domain.Entities.Employees;
using Core.Domain.Entities.Qualifications;

namespace Core.Application.Contracts.Persistence;

public interface IEducationRepository : IGenericRepository<Education>
{
    public Task<Education?> GetByIdWithDetailsAsync(
     Guid id, CancellationToken ct = default);

    public Task<IReadOnlyList<Education>> GetAllWithDetailsAsync(
         CancellationToken ct = default);

    public  Task<IReadOnlyList<EmployeeEducation>> GetByEmployeeIdWithDetailsAsync(
        Guid employeeId, CancellationToken ct = default);

    // IEducationRepository
    Task<bool> ExistsAsync(
        string institute,
        string fieldOfStudy,
        CancellationToken cancellationToken,
        Guid? excludeId = null);

    // IEducationRepository
    Task<bool> HasEmployeesAsync(Guid educationId, CancellationToken cancellationToken);
}