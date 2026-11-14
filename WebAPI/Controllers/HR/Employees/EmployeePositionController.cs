using Core.Application.DTOs.HR.Employees.EmployeePosition;
using Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.CreateEmployeePosition;
using Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.DeleteEmployeePosition;
using Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.UpdateEmployeePosition;
using Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeePositionById;
using Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeePositionList;
using Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeePositionsByEmployeeId;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.HR.Employees;

[Route("api/[controller]")]
public class EmployeePositionController : ApiControllerBase
{
    public EmployeePositionController(IMediator mediator) : base(mediator)
    {
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EmployeePositionListDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Mediator.Send(new GetEmployeePositionListQuery(), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EmployeePositionDetailsDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new GetEmployeePositionByIdQuery { Id = id }, ct));

    [HttpGet("by-employee/{employeeId:guid}")]
    [ProducesResponseType(typeof(IReadOnlyList<EmployeePositionListDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByEmployeeId(Guid employeeId, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new GetEmployeePositionsByEmployeeIdQuery { EmployeeId = employeeId }, ct));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateEmployeePositionDTO dto, CancellationToken ct)
    {
        var result = await Mediator.Send(
            new CreateEmployeePositionCommand { CreateEmployeePositionDTO = dto }, ct);

        if (result.IsFailure)
            return HandleResult(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Value }, new { id = result.Value });
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id, [FromBody] UpdateEmployeePositionDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new UpdateEmployeePositionCommand { Id = id, UpdateEmployeePositionDTO = dto }, ct));

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new DeleteEmployeePositionCommand { Id = id }, ct));
}