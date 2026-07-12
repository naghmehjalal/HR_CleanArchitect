using AutoMapper;
using Core.Application.Contracts;
using Core.Application.Contracts.Persistence;
using Core.Application.Responses;
using MediatR;
using static Core.Application.Responses.ResponseMessages;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.DeleteEducation;

public class DeleteEducationCommandHandler : IRequestHandler<DeleteEducationCommand, BaseCommandResponse>
{
    private readonly IEducationRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteEducationCommandHandler(IEducationRepository repository
        , IMapper mapper
        , IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }
    public async Task<BaseCommandResponse> Handle(DeleteEducationCommand request, CancellationToken cancellationToken)
    {
        var validator = new DeleteEducationCommandValidator();

        var validationResult = await validator.ValidateAsync(
            request,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            return new BaseCommandResponse
            {
                Success = false,
                Message = ValidationFailed,
                Errors = validationResult.Errors
                    .Select(x => x.ErrorMessage)
                    .ToList()
            };
        }
        var existingEducation = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (existingEducation is null)
        {
            return new BaseCommandResponse
            {
                Success = false,
                Message = NotFound
            };
        }
        await _repository.DeleteAsync(existingEducation, cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);
        return new BaseCommandResponse
        {
            Success = true,
            Message = DeleteSuccess,
            Id = existingEducation.Id
        };
    }
}
