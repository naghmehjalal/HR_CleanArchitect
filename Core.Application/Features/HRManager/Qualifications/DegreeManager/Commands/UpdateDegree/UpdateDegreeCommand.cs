using Core.Application.DTOs.HR.Qualifications.Degree;
using Core.Application.Responses;
using MediatR;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.UpdateDegree
{
    public class UpdateDegreeCommand : IRequest<BaseCommandResponse>
    {
        public UpdateDegreeDTO UpdateDegreeDTO { get; set; } = null!;
    }
}
