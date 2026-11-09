using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Organization.Department.Commands.DeleteDepartment;

public class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommand, Result>
{
    private readonly IDepartmentRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteDepartmentCommandHandler(IDepartmentRepository repository, IMapper mapper,
    IUnitOfWork unitOfWork)
    {
        _repository=repository;
        _mapper=mapper;
        _unitOfWork=unitOfWork;
    }

    public async Task<Result> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
    {
        //var validator = new DeleteDepartmentCommandValidator();
        //var validationResult = await validator.ValidateAsync(request, cancellationToken);

        //if (!validationResult.IsValid)
        //    return Result.Failure(Error.Validation("DeleteDepartmentCommand", validationResult));

        var existingDepartment = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (existingDepartment is null)
            return Result.Failure(Error.NotFoundById("DeleteDepartmentCommand", request.Id));


        await _repository.DeleteAsync(existingDepartment, cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);
        return Result.Success();

    }
}
