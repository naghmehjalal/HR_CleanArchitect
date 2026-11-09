using Core.Application.Contracts;
using Infrastructure.Persistence.Context;
namespace Infrastructure.Persistence.Repositories;
public class UnitOfWork(PersistenceContext context) : IUnitOfWork
{
    public Task<int> SaveAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);
}