using Core.Domain.Entities.Qualifications;

namespace Core.Application.Contracts.Persistence;

public interface IDegreeRepository : IGenericRepository<Degree>
{
    Task<bool> TitleExistsAsync(
        string title, Guid? excludeId = null, CancellationToken ct = default);

    Task<bool> HasEmployeeEducationsAsync(Guid degreeId, CancellationToken ct = default);
}