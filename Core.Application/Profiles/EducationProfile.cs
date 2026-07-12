using AutoMapper;
using Core.Application.DTOs.HR.Qualifications.Education;
using Core.Domain.Entities.Qualifications;

namespace Core.Application.Profiles
{
    public class EducationProfile : Profile
    {
        public EducationProfile()
        {
            CreateMap<Education, CreateEducationDTO>().ReverseMap();
            CreateMap<Education,UpdateEducationDTO>().ReverseMap();
            CreateMap<Education, EducationDetailsDTO>().ReverseMap();
            CreateMap<Education, EducationListDTO>().ReverseMap();
        }
    }
}
