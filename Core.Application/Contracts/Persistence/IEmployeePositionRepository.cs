using Core.Domain.Entities.Employees;

namespace Core.Application.Contracts.Persistence;

public interface IEmployeePositionRepository : IGenericRepository<EmployeePosition>
{
    Task<bool> OverlapsAsync(
        Guid employeeId, DateOnly startDate, DateOnly? endDate,
        Guid? excludeId = null, CancellationToken ct = default);

    Task<EmployeePosition?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<EmployeePosition>> GetAllWithDetailsAsync(CancellationToken ct = default);

    Task<IReadOnlyList<EmployeePosition>> GetByEmployeeIdWithDetailsAsync(
        Guid employeeId, CancellationToken ct = default);
}