using Core.Domain.Entities.Qualifications;

namespace Core.Application.Contracts.Persistence;

public interface IEducationRepository : IGenericRepository<Education>
{
    Task<Education?> GetByIdWithDetailsAsync(
        Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<Education>> GetAllWithDetailsAsync(
        CancellationToken ct = default);

    Task<IReadOnlyList<Education>> GetByEmployeeIdWithDetailsAsync(
        Guid employeeId, CancellationToken ct = default);
}