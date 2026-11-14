using Core.Application.Contracts.Persistence;
using Core.Domain.Entities.Employees;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.HRManager;

public class EmployeePositionRepository(PersistenceContext context)
    : GenericRepository<EmployeePosition>(context), IEmployeePositionRepository
{
    public Task<bool> OverlapsAsync(
        Guid employeeId, DateOnly startDate, DateOnly? endDate,
        Guid? excludeId = null, CancellationToken ct = default)
        => Context.EmployeePositions.AnyAsync(ep =>
            ep.EmployeeId == employeeId &&
            (excludeId == null || ep.Id != excludeId) &&
            (endDate == null || ep.StartDate < endDate.Value) &&
            (ep.EndDate == null || ep.EndDate.Value > startDate), ct);

    public Task<EmployeePosition?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default)
        => Context.EmployeePositions
            .AsNoTracking()
            .Include(ep => ep.Employee)
            .Include(ep => ep.Position)
            .FirstOrDefaultAsync(ep => ep.Id == id, ct);

    public async Task<IReadOnlyList<EmployeePosition>> GetAllWithDetailsAsync(
        CancellationToken ct = default)
        => await Context.EmployeePositions
            .AsNoTracking()
            .Include(ep => ep.Employee)
            .Include(ep => ep.Position)
            .OrderByDescending(ep => ep.StartDate)
            .ToListAsync(ct);

    //public async Task<IReadOnlyList<EmployeePosition>> GetByEmployeeIdWithDetailsAsync(
    //    Guid employeeId, CancellationToken ct = default)
    //    => await Context.EmployeePositions
    //        .AsNoTracking()
    //        .Include(ep => ep.Position)
    //        .Include(ep => ep.Employee)
    //        .Where(ep => ep.EmployeeId == employeeId)
    //        .OrderByDescending(ep => ep.StartDate)
    //        .ToListAsync(ct);

    public async Task<IReadOnlyList<EmployeePosition>> GetByEmployeeIdWithDetailsAsync(
    Guid employeeId, CancellationToken ct = default)
    => await Context.EmployeePositions
        .AsNoTracking()
        .Include(ep => ep.Employee)
        .Include(ep => ep.Position)
        .Where(ep => ep.EmployeeId == employeeId)
        .OrderByDescending(ep => ep.StartDate)
        .ToListAsync(ct);
}