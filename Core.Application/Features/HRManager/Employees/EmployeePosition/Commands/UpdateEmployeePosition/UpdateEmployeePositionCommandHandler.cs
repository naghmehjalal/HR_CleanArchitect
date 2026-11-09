using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.UpdateEmployeePosition;

public class UpdateEmployeePositionCommandHandler : IRequestHandler<UpdateEmployeePositionCommand, Result>
{
    private readonly IEmployeePositionRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEmployeePositionCommandHandler(IEmployeePositionRepository repository, IMapper mapper,
    IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateEmployeePositionCommand request, CancellationToken cancellationToken)
    {
        //var validator = new UpdateEmployeePositionCommandValidator();
        //var validatorResult = await validator.ValidateAsync(request, cancellationToken);

        //if (!validatorResult.IsValid)
        //{
        //    return Result<Guid>.Failure(
        //      Error.Validation("UpdateEmployeePositionCommand", validatorResult));

        //}

        var existingEmployeePosition = await _repository.GetByIdAsync(request.Id);
        if (existingEmployeePosition == null)
        {
            return Result<Guid>.Failure(
                Error.NotFoundById("UpdateEmployeePositionCommand", request.Id));
        }

        _mapper.Map(request.UpdateEmployeePositionDTO, existingEmployeePosition);
        await _unitOfWork.SaveAsync(cancellationToken);
        return Result<Guid>.Success();
    }
}
