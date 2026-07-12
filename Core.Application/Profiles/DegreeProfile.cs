using AutoMapper;
using Core.Application.DTOs.HR.Qualifications.Degree;
using Core.Domain.Entities.Qualifications;

namespace Core.Application.Profiles;
public class DegreeProfile :Profile
{
    public DegreeProfile()
    {
        CreateMap<Degree, CreateDegreeDTO>().ReverseMap();
        CreateMap<Degree, UpdateDegreeDTO>().ReverseMap();
        CreateMap<Degree, DegreeListDTO>().ReverseMap();
        CreateMap<Degree, DegreeDetailsDTO>().ReverseMap();
    }
}
