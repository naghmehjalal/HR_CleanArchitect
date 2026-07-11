using AutoMapper;
using Core.Application.DTOs.HR.Organization.Position;
using Core.Domain.Entities.Organization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.Profiles;

public class PositionProfile :Profile
{
    public PositionProfile()
    {
        CreateMap<Position,CreatePositionDTO>().ReverseMap();
        CreateMap<Position, UpdatePositionDTO>().ReverseMap();
        CreateMap<Position, PositionDetailsDTO>().ReverseMap();
        CreateMap<Position, PositionListDTO>().ReverseMap();
    }
}
