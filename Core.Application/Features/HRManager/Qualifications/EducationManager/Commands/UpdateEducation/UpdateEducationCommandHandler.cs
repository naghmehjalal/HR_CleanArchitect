using AutoMapper;
using Core.Application.Contracts;
using Core.Application.Contracts.Persistence;
using Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.UpdateDegree;
using Core.Application.Responses;
using MediatR;
using static Core.Application.Responses.ResponseMessages;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.UpdateEducation;
public class UpdateEducationCommandHandler : IRequestHandler<UpdateEducationCommand,BaseCommandResponse>
{
    private readonly IEducationRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEducationCommandHandler(IEducationRepository repository
        , IMapper mapper
        , IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }
    public async Task<BaseCommandResponse> Handle(UpdateEducationCommand request, CancellationToken cancellationToken)
    {
        var validator = new UpdateEducationCommandValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            return new BaseCommandResponse
            {
                Success = false,
                Message = UpdateFailed,
                Errors = validationResult.Errors
                    .Select(x => x.ErrorMessage)
                    .ToList()
            };
        }

        var existingEducation = await _repository.GetByIdAsync(request.UpdateEducationDTO.Id, cancellationToken);
        if (existingEducation == null)
        {
            return new BaseCommandResponse
            {
                Success = false,
                Message = NotFound
            };
        }
        _mapper.Map(request.UpdateEducationDTO, existingEducation);
        await _unitOfWork.SaveAsync(cancellationToken);
        return new BaseCommandResponse
        {
            Success = true,
            Message = UpdateSuccess,
            Id = existingEducation.Id
        };
    }
}
