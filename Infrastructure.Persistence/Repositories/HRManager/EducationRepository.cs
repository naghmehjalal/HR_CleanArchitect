using Core.Application.IServices.SecurityManager;
using Core.Domain.Entities.Qualifications;
using Core.Application.Contracts.Persistence;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories.HRManager
{
    public class EducationRepository : GenericRepository<Education>,IEducationRepository
    {
        public EducationRepository(PersistenceContext context, ICurrentUserService currentUserService)
            : base(context, currentUserService)
        {
        }
    }
}
