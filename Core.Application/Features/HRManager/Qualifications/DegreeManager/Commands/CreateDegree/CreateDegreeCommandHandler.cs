using Core.Application.Contracts;
using Core.Domain.Entities.Qualifications;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.CreateDegree;

public class CreateDegreeCommandHandler : IRequestHandler<CreateDegreeCommand, Result<Guid>>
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
    public async Task<Result<Guid>> Handle(CreateDegreeCommand request, CancellationToken cancellationToken)
    {
        //var validator = new CreateDegreeCommandValidator();
        //var validationResult = await validator.ValidateAsync(request, cancellationToken);
       
        //if (!validationResult.IsValid)
        //{
        //    return Result<Guid>.Failure(
        //   Error.Validation("CreateDegreeCommand", validationResult));
        //}

        var degree = _mapper.Map<Degree>(request.CreateDegreeDTO);
        await _repository.CreateAsync(degree, cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);

        return Result<Guid>.Success(degree.Id);
    }
}
