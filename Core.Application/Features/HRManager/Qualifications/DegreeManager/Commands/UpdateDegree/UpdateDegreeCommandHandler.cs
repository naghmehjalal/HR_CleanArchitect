using Core.Application.Contracts;
using Core.Domain.Entities.Qualifications;
namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.UpdateDegree;
public class UpdateDegreeCommandHandler : IRequestHandler<UpdateDegreeCommand, Result>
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
    public async Task<Result> Handle(UpdateDegreeCommand request, CancellationToken cancellationToken)
    {
        //var validator = new UpdateDegreeCommandValidator();
        //var validationResult = await validator.ValidateAsync(request,cancellationToken);

        //if (!validationResult.IsValid)
        //    return Result<Guid>.Failure(Error.Validation("UpdateDegreeCommand", validationResult));

        var existingDegree = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (existingDegree == null)
            return Result<Guid>.Failure(Error.NotFoundById("UpdateDegreeCommand", request.Id));

        _mapper.Map(request.UpdateDegreeDTO, existingDegree);
        await _unitOfWork.SaveAsync(cancellationToken);
        return Result<Guid>.Success();
    }
}
