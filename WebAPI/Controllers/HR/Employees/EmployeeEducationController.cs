using Core.Application.DTOs.HR.Employees.EmployeeEducation;
using Core.Application.Features.HRManager.Employees.EmployeeEducation.Commands.CreateEmployeeEducation;
using Core.Application.Features.HRManager.Employees.EmployeeEducation.Commands.DeleteEmployeeEducation;
using Core.Application.Features.HRManager.Employees.EmployeeEducation.Commands.UpdateEmployeeEducation;
using Core.Application.Features.HRManager.Employees.EmployeeEducation.Queries.GetEmployeeEducationById;
using Core.Application.Features.HRManager.Employees.EmployeeEducation.Queries.GetEmployeeEducationList;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Extensions;

namespace WebAPI.Controllers.HR.Employees;

public class EmployeeEducationController(IMediator mediator) : ApiControllerBase(mediator)
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EmployeeEducationListDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => HandleResult(await Mediator.Send(new GetEmployeeEducationListQuery(), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EmployeeEducationDetailsDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new GetEmployeeEducationByIdQuery { Id = id }, ct));

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeEducationDTO dto, CancellationToken ct)
    {
        var result = await Mediator.Send(
            new CreateEmployeeEducationCommand { CreateEmployeeEducationDTO = dto }, ct);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value }, result.Value)
            : result.ToProblem();
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEmployeeEducationDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new UpdateEmployeeEducationCommand { Id = id, UpdateEmployeeEducationDTO = dto }, ct));

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new DeleteEmployeeEducationCommand { Id = id }, ct));
}