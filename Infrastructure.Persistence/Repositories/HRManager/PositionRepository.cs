using Core.Application.Contracts.Persistence;
using Core.Domain.Entities.Organization;
using Infrastructure.Persistence.Context;
namespace Infrastructure.Persistence.Repositories.HRManager;
public class PositionRepository(PersistenceContext context) 
    : GenericRepository<Position>(context), IPositionRepository
{
}
