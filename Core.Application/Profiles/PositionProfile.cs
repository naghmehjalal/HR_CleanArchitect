using Core.Application.DTOs.HR.Organization.Position;
using Core.Domain.Entities.Organization;

namespace Core.Application.Profiles;

public class PositionProfile :Profile
{
    public PositionProfile()
    {
        CreateMap<Position,CreatePositionDTO>().ReverseMap();
        CreateMap<UpdatePositionDTO,Position>()
       .ForMember(x => x.Id, opt => opt.Ignore())
       .ForMember(x => x.CreatedAtUtc, opt => opt.Ignore())
       .ForMember(x => x.CreatedBy, opt => opt.Ignore());
        CreateMap<Position,UpdatePositionDTO>();
        CreateMap<Position,PositionDetailsDTO>().ReverseMap();
        CreateMap<Position,PositionListDTO>();
    }
}
