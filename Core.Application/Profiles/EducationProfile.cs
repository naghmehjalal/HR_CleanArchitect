using Core.Application.Common.Mapping;
using Core.Application.DTOs.HR.Qualifications.Education;
using Core.Domain.Entities.Qualifications;

namespace Core.Application.Profiles;

public class EducationProfile : Profile
{
    public EducationProfile()
    {
        // DTO → Entity
        CreateMap<CreateEducationDTO, Education>()
            .ForMember(x => x.Id, opt => opt.Ignore())
            .ForMember(x => x.EmployeeEducations, opt => opt.Ignore())
            .IgnoreAuditFields();

        CreateMap<UpdateEducationDTO, Education>()
            .ForMember(x => x.Id, opt => opt.Ignore())
            .ForMember(x => x.EmployeeEducations, opt => opt.Ignore())
            .IgnoreAuditFields();

        // Entity → DTO
        CreateMap<Education, UpdateEducationDTO>();
        CreateMap<Education, EducationDetailsDTO>();
        CreateMap<Education, EducationListDTO>();
    }
}