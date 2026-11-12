using Core.Application.Contracts;
using Core.Domain.Entities.Organization;

public interface IDepartmentRepository : IGenericRepository<Department>
{
    Task<bool> NameExistsAsync(string name, Guid? excludeId, CancellationToken ct = default);
    Task<bool> HasPositionsAsync(Guid departmentId, CancellationToken ct = default);
}