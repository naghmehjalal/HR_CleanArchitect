using Core.Application.Contracts.Persistence;
using Core.Domain.Entities.Qualifications;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.HRManager;

public class DegreeRepository(PersistenceContext context)
    : GenericRepository<Degree>(context), IDegreeRepository
{
    public Task<bool> TitleExistsAsync(
        string title, Guid? excludeId = null, CancellationToken ct = default)
        => Context.Degrees.AnyAsync(x =>
            x.Title == title &&
            (excludeId == null || x.Id != excludeId), ct);

    public Task<bool> HasEducationsAsync(Guid degreeId, CancellationToken ct = default)
        => Context.Educations.AnyAsync(x => x.DegreeId == degreeId, ct);
}