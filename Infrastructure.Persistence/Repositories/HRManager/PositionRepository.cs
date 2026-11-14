using Core.Application.Contracts.Persistence;
using Core.Domain.Entities.Organization;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.HRManager;

public class PositionRepository(PersistenceContext context)
    : GenericRepository<Position>(context), IPositionRepository
{
    public Task<bool> TitleExistsAsync(
        Guid departmentId, string title, Guid? excludeId = null, CancellationToken ct = default)
        => Context.Positions.AnyAsync(p =>
            p.DepartmentId == departmentId &&
            p.Title == title &&
            (excludeId == null || p.Id != excludeId), ct);

 
    public Task<bool> HasEmployeesAsync(Guid positionId, CancellationToken ct = default)
    => Context.EmployeePositions.AnyAsync(ep => ep.PositionId == positionId, ct);

    public Task<List<Position>> GetAllWithDepartmentAsync(CancellationToken ct = default)
    => Context.Positions
        .AsNoTracking()
        .Include(p => p.Department)
        .OrderBy(p => p.Title)
        .ToListAsync(ct);

    public Task<Position?> GetByIdWithDepartmentAsync(Guid id, CancellationToken ct = default)
    => Context.Positions
        .AsNoTracking()
        .Include(p => p.Department)
        .FirstOrDefaultAsync(p => p.Id == id, ct);

}