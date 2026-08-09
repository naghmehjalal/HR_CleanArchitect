using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Employees.Employee.Commands.DeleteEmployee
{
    public class DeleteEmployeeCommandHandler :IRequestHandler<DeleteEmployeeCommand, Result>
    {
        private readonly IEmployeeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteEmployeeCommandHandler(IEmployeeRepository repository, 
        IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            var validateor = new DeleteEmployeeCommandvalidator();
            var validationResult = await validateor.ValidateAsync(request);

            if (!validationResult.IsValid)
                return Result.Failure(Error.Validation("DeleteEmployeeCommand", validationResult));
               
            var existingEmployee = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (existingEmployee is null)
                return Result.Failure(Error.NotFound("DeleteEmployeeCommand", request.Id));

            await _repository.DeleteAsync(existingEmployee, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return Result.Success();
        }
    }
}
