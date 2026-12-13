using Core.Domain.Entities.Organization;

namespace Core.Application.Contracts.Persistence;

public interface IDepartmentRepository : IGenericRepository<Department>
{
    Task<bool> NameExistsAsync(
        string name, Guid? excludeId = null, CancellationToken ct = default);

    Task<bool> HasPositionsAsync(Guid departmentId, CancellationToken ct = default);

    Task<IReadOnlyList<Department>> SearchAsync(string term, int take, CancellationToken ct = default);
}