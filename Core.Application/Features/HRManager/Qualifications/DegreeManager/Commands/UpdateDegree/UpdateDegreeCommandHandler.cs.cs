using AutoMapper;
using Core.Application.Contracts;
using Core.Application.Responses;
using Core.Domain.Entities.Qualifications;
using MediatR;
using static Core.Application.Responses.ResponseMessages;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.UpdateDegree;

public class UpdateDegreeCommandHandler : IRequestHandler<UpdateDegreeCommand, BaseCommandResponse>
{
    private readonly IGenericRepository<Degree> _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateDegreeCommandHandler(IGenericRepository<Degree> repository
        , IMapper mapper
        , IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }
    public async Task<BaseCommandResponse> Handle(UpdateDegreeCommand request, CancellationToken cancellationToken)
    {
        var validator = new UpdateDegreeCommandValidator();
        var validationResult = await validator.ValidateAsync(request,cancellationToken);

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

        var existingDegree = await _repository.GetByIdAsync(request.UpdateDegreeDTO.Id, cancellationToken);
        if (existingDegree == null)
        {
            return new BaseCommandResponse
            {
                Success = false,
                Message = NotFound
            };
        }
        _mapper.Map(request.UpdateDegreeDTO, existingDegree);
        await _unitOfWork.SaveAsync(cancellationToken);
        return new BaseCommandResponse
        {
            Success = true,
            Message = UpdateSuccess,
            Id = existingDegree.Id
        };
    }
}
