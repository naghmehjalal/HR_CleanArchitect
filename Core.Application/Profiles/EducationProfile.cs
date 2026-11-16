using Core.Application.Common.Mapping;
using Core.Application.DTOs.HR.Qualifications.Education;
using Core.Domain.Entities.Qualifications;

namespace Core.Application.Profiles;

public class EducationProfile : Profile
{
    public EducationProfile()
    {
        // Command → Entity
        CreateMap<CreateEducationDTO, Education>()
            .ForMember(x => x.Id, opt => opt.Ignore())
            .ForMember(x => x.Employee, opt => opt.Ignore())
            .ForMember(x => x.Degree, opt => opt.Ignore())
            .IgnoreAuditFields();

        CreateMap<UpdateEducationDTO, Education>()
            .ForMember(x => x.Id, opt => opt.Ignore())
            .ForMember(x => x.EmployeeId, opt => opt.Ignore())
            .ForMember(x => x.Employee, opt => opt.Ignore())
            .ForMember(x => x.Degree, opt => opt.Ignore())
            .IgnoreAuditFields();

        // Entity → DTO
        CreateMap<Education, UpdateEducationDTO>();

        CreateMap<Education, EducationDetailsDTO>()
            .ForMember(x => x.EmployeeName,
                opt => opt.MapFrom(s => s.Employee.FirstName + " " + s.Employee.LastName))
            .ForMember(x => x.DegreeTitle,
                opt => opt.MapFrom(s => s.Degree.Title));

        CreateMap<Education, EducationListDTO>()
            .ForMember(x => x.EmployeeName,
                opt => opt.MapFrom(s => s.Employee.FirstName + " " + s.Employee.LastName))
            .ForMember(x => x.DegreeTitle,
                opt => opt.MapFrom(s => s.Degree.Title));
    }
}