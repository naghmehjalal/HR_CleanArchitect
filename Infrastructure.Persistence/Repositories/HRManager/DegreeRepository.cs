using Core.Application.Contracts.Persistence;
using Core.Application.IServices.SecurityManager;
using Core.Domain.Entities.Qualifications;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories.HRManager
{
    public class DegreeRepository : GenericRepository<Degree>, IDegreeRepository
    {
         public DegreeRepository(PersistenceContext context, ICurrentUserService currentUserService) 
            : base(context, currentUserService)
        {
        }
    }
}
