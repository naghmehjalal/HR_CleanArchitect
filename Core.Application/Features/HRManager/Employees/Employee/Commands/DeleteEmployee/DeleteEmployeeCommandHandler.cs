using Core.Application.Contracts;
using static Core.Application.Responses.ResponseMessages;

namespace Core.Application.Features.HRManager.Employees.Employee.Commands.DeleteEmployee
{
    public class DeleteEmployeeCommandHandler :IRequestHandler<DeleteEmployeeCommand,BaseCommandResponse>
    {
        private readonly IEmployeeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteEmployeeCommandHandler(IEmployeeRepository repository, 
        IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        public async Task<BaseCommandResponse> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            var validateor = new DeleteEmployeeCommandvalidator();
            var validationResult = await validateor.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return new BaseCommandResponse
                {
                    Success = false,
                    Message = ValidationFailed,
                    Errors = validationResult.Errors
                        .Select(x => x.ErrorMessage)
                        .ToList()
                };
            }
            var existingEmployee = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (existingEmployee is null)
            {
                return new BaseCommandResponse
                {
                    Success = false,
                    Message = NotFound
                };
            }

            await _repository.DeleteAsync(existingEmployee, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return new BaseCommandResponse
            {
                Success = true,
                Message = DeleteSuccess,
                Id = existingEmployee.Id
            };
        }
    }
}
