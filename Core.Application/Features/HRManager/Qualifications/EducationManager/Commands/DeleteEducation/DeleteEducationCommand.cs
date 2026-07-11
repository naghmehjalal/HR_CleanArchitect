using Core.Application.Responses;
using MediatR;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.DeleteEducation;
public class DeleteEducationCommand :IRequest<BaseCommandResponse>
{
    public Guid Id { get; set; }
}
