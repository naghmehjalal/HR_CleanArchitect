using AutoMapper;
using Core.Application.Contracts;
using Core.Application.Contracts.Persistence;
using Core.Application.Responses;
using Core.Domain.Entities.Qualifications;
using MediatR;
using static Core.Application.Responses.ResponseMessages;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.CreateDegree;

public class CreateDegreeCommandHandler : IRequestHandler<CreateDegreeCommand, BaseCommandResponse>
{
    private readonly IDegreeRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public CreateDegreeCommandHandler(IDegreeRepository repository, IMapper mapper, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }
    public async Task<BaseCommandResponse> Handle(CreateDegreeCommand request, CancellationToken cancellationToken)
    {
        var validator = new CreateDegreeCommandValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
       
        if (!validationResult.IsValid)
        {
            return new BaseCommandResponse
            {
                Success = false,
                Message = CreateFailed,
                Errors = validationResult.Errors
                    .Select(x => x.ErrorMessage)
                    .ToList()
            };
        }

        var degree = _mapper.Map<Degree>(request.CreateDegreeDTO);
        await _repository.CreateAsync(degree, cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);
        return new BaseCommandResponse
        {
            Success = true,
            Message = CreateSuccess,
            Id = degree.Id
        };
    }
}
