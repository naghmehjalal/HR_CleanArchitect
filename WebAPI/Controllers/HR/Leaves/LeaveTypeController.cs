using Core.Application.DTOs.HR.Leaves.LeaveType;
using Core.Application.Features.HRManager.Leaves.LeaveType.Commands.CreateLeaveType;
using Core.Application.Features.HRManager.Leaves.LeaveType.Commands.DeleteLeaveType;
using Core.Application.Features.HRManager.Leaves.LeaveType.Commands.UpdateLeaveType;
using Core.Application.Features.HRManager.Leaves.LeaveType.Queries.GetLeaveTypeById;
using Core.Application.Features.HRManager.Leaves.LeaveType.Queries.GetLeaveTypeList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.HR.Leaves;

public class LeaveTypeController(IMediator mediator) : ApiControllerBase(mediator)
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<LeaveTypeListDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Mediator.Send(new GetLeaveTypeListQuery(), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType<LeaveTypeDetailsDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new GetLeaveTypeByIdQuery { Id = id }, ct));

    [HttpPost]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        [FromBody] CreateLeaveTypeDTO dto, CancellationToken ct)
    {
        var result = await Mediator.Send(
            new CreateLeaveTypeCommand { CreateLeaveTypeDTO = dto }, ct);

        if (!result.IsSuccess)
            return HandleResult(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Value }, result.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id, [FromBody] UpdateLeaveTypeDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new UpdateLeaveTypeCommand { Id = id, UpdateLeaveTypeDTO = dto }, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new DeleteLeaveTypeCommand { Id = id }, ct));
}