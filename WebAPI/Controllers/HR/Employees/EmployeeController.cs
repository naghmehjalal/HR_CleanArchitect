using Core.Application.DTOs.HR.Employees.Employee;
using Core.Application.Features.HRManager.Employees.Employee.Commands.CreateEmployee;
using Core.Application.Features.HRManager.Employees.Employee.Commands.DeleteEmployee;
using Core.Application.Features.HRManager.Employees.Employee.Commands.UpdateEmployee;
using Core.Application.Features.HRManager.Employees.Employee.Queries.GetEmployeeList;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Extensions;

namespace WebAPI.Controllers.HR.Employees;

public class EmployeeController(IMediator mediator) : ApiControllerBase(mediator)
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EmployeeListDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Mediator.Send(new GetEmployeeListQuery(), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EmployeeDetailsDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    => HandleResult(await Mediator.Send(new GetEmployeeByIdQuery { Id = id }, ct));

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeDTO dto, CancellationToken ct)
    {
        var result = await Mediator.Send(new CreateEmployeeCommand { CreateEmployeeDTO = dto }, ct);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value }, result.Value)
            : result.ToProblem();
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEmployeeDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new UpdateEmployeeCommand { Id = id, UpdateEmployeeDTO = dto }, ct));

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new DeleteEmployeeCommand { Id = id }, ct));


}