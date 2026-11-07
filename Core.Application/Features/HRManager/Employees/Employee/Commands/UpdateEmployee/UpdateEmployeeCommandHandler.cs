//using Core.Application.Contracts;
//namespace Core.Application.Features.HRManager.Employees.Employee.Commands.UpdateEmployee;
//public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, Result>
//{
//    private readonly IEmployeeRepository _repository;
//    private readonly IMapper _mapper;
//    private readonly IUnitOfWork _unitOfWork;

//    public UpdateEmployeeCommandHandler(IEmployeeRepository repository, IMapper mapper,
//    IUnitOfWork unitOfWork)
//    {
//        _repository = repository;
//        _mapper = mapper;
//        _unitOfWork = unitOfWork;
//    }

//    public async Task<Result> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
//    {
//        //var validator = new UpdateEmployeeCommandValidator();
//        //var validationResult = await validator.ValidateAsync(request, cancellationToken);

//        //if (!validationResult.IsValid)
//        //    return Result<Guid>.Failure(Error.Validation("UpdateEmployeeCommand", validationResult));
//        var existingEmployee = await _repository.GetByIdAsync(request.Id);
//        if (existingEmployee == null)
//                return Result<Guid>.Failure(Error.NotFound("UpdateEmployeeCommand", request.Id));

//        _mapper.Map(request.UpdateEmployeeDTO, existingEmployee);
//        await _unitOfWork.SaveAsync(cancellationToken);
//        return Result<Guid>.Success();
//    }
//}

using Core.Application.Contracts;
using EmployeeEntity = Core.Domain.Entities.Employees.Employee;

namespace Core.Application.Features.HRManager.Employees.Employee.Commands.UpdateEmployee;

public class UpdateEmployeeCommandHandler(
    IEmployeeRepository repository,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateEmployeeCommand, Result>
{
    public async Task<Result> Handle(
        UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (employee is null)
            return Result.Failure(Error.NotFound("Employee", request.Id));

        mapper.Map(request.UpdateEmployeeDTO, employee);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}
