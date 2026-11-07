using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Organization.Department.Commands.CreateDepartment;
public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, Result<Guid>>
{
    private readonly IDepartmentRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public CreateDepartmentCommandHandler(IDepartmentRepository repository, IMapper mapper,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        //var validator = new CreateDepartmentCommandValidator();
        //var validationResult = await validator.ValidateAsync(request, cancellationToken);

        //if (!validationResult.IsValid)
        //{
        //    return Result<Guid>.Failure(
        //      Error.Validation("CreateDepartmentCommand", validationResult));
        //}
        var department = _mapper.Map<Domain.Entities.Organization.Department>(request.CreateDepartmentDTO);
        await _repository.CreateAsync(department, cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);

        return Result<Guid>.Success(department.Id);
    }
}
