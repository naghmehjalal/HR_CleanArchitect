using Core.Domain.Entities.Organization;
namespace Core.Application.Contracts.Persistence;
public interface IPositionRepository : IGenericRepository<Position>
{
    Task<bool> HasEmployeesAsync(Guid positionId, CancellationToken ct = default);

    Task<bool> TitleExistsAsync(
        Guid departmentId, string title, Guid? excludeId = null, CancellationToken ct = default);

    Task<List<Position>> GetAllWithDepartmentAsync(CancellationToken ct = default);

    Task<Position?> GetByIdWithDepartmentAsync(Guid id, CancellationToken ct = default);
}