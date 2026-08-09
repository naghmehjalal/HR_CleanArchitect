using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.DeleteEmployeePosition
{
    public class DeleteEmployeePositionCommandHandler : IRequestHandler<DeleteEmployeePositionCommand, Result>
    {
        private readonly IEmployeeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteEmployeePositionCommandHandler(IEmployeeRepository repository,
        IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(DeleteEmployeePositionCommand request, CancellationToken cancellationToken)
        {
            var validateor = new DeleteEmployeePositionCommandValidator();
            var validationResult = await validateor.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return Result.Failure(Error.Validation("DeleteEmployeePositionCommand", validationResult));
                //return new BaseCommandResponse
                //{
                //    Success = false,
                //    Message = ValidationFailed,
                //    Errors = validationResult.Errors
                //        .Select(x => x.ErrorMessage)
                //        .ToList()
                //};
            }
            var existingEmployeePosition = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (existingEmployeePosition is null)
            {
                return Result.Failure(Error.NotFound("DeleteEmployeePositionCommand", request.Id));
                //return new BaseCommandResponse
                //{
                //    Success = false,
                //    Message = NotFound
                //};
            }

            await _repository.DeleteAsync(existingEmployeePosition, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return Result.Success();
            //return new BaseCommandResponse
            //{
            //    Success = true,
            //    Message = DeleteSuccess,
            //    Id = existingEmployeePosition.Id
            //};
        }
    }
}
