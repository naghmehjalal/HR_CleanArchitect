using Core.Application.Common.Mapping;
using Core.Application.DTOs.HR.Qualifications.Degree;
using Core.Domain.Entities.Qualifications;

namespace Core.Application.Profiles;

public class DegreeProfile : Profile
{
    public DegreeProfile()
    {
        // Command → Entity
        CreateMap<CreateDegreeDTO, Degree>()
            .ForMember(x => x.Id, opt => opt.Ignore())
            .ForMember(x => x.EmployeeEducations, opt => opt.Ignore())
            .IgnoreAuditFields();

        CreateMap<UpdateDegreeDTO, Degree>()
            .ForMember(x => x.Id, opt => opt.Ignore())
            .ForMember(x => x.EmployeeEducations, opt => opt.Ignore())
            .IgnoreAuditFields();

        // Entity → DTO
        CreateMap<Degree, UpdateDegreeDTO>();
        CreateMap<Degree, DegreeDetailsDTO>();
        CreateMap<Degree, DegreeListDTO>();
    }
}