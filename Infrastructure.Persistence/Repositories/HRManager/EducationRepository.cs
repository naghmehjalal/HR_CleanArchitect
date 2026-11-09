using Core.Application.Contracts.Persistence;
using Core.Domain.Entities.Qualifications;
using Infrastructure.Persistence.Context;
namespace Infrastructure.Persistence.Repositories.HRManager;
public class EducationRepository(PersistenceContext context) 
    : GenericRepository<Education>(context), IEducationRepository
{
}
