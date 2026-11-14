using Core.Application.Common.Mapping;
using Core.Application.DTOs.HR.Organization.Position;
using PositionEntity = Core.Domain.Entities.Organization.Position;

namespace Core.Application.Profiles;

public class PositionProfile : Profile
{
    public PositionProfile()
    {
        CreateMap<PositionEntity, UpdatePositionDTO>();
        CreateMap<PositionEntity, PositionListDTO>()
            .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department.Name));

        CreateMap<PositionEntity, PositionDetailsDTO>()
            .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department.Name));

        CreateMap<CreatePositionDTO, PositionEntity>()
            .IgnoreAuditFields()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Department, o => o.Ignore());

        CreateMap<UpdatePositionDTO, PositionEntity>()
    .IgnoreAuditFields()
    .ForMember(d => d.Id, o => o.Ignore())
    .ForMember(d => d.DepartmentId, o => o.Ignore())
    .ForMember(d => d.Department, o => o.Ignore());

    }
}