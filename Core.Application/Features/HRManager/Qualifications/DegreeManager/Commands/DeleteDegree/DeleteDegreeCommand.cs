using Core.Application.Responses;
using MediatR;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.DeleteDegree;
public class DeleteDegreeCommand :IRequest<BaseCommandResponse>
{
    public Guid Id { get; set; }
}
