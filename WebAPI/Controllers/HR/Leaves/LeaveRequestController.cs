using Core.Application.DTOs.HR.Leaves.LeaveRequest;
using Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.ApproveLeaveRequest;
using Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.CancelLeaveRequest;
using Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.CreateLeaveRequest;
using Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.DeleteLeaveRequest;
using Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.RejectLeaveRequest;
using Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.UpdateLeaveRequest;
using Core.Application.Features.HRManager.Leaves.LeaveRequest.Queries.GetLeaveRequestById;
using Core.Application.Features.HRManager.Leaves.LeaveRequest.Queries.GetLeaveRequestList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.HR.Leaves;

[Route("api/[controller]")]
public class LeaveRequestController : ApiControllerBase
{
    public LeaveRequestController(IMediator mediator) : base(mediator)
    {
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LeaveRequestListDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Mediator.Send(new GetLeaveRequestListQuery(), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(LeaveRequestDetailsDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new GetLeaveRequestByIdQuery { Id = id }, ct));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateLeaveRequestDTO dto, CancellationToken ct)
    {
        var result = await Mediator.Send(
            new CreateLeaveRequestCommand { CreateLeaveRequestDTO = dto }, ct);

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
        Guid id, [FromBody] UpdateLeaveRequestDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new UpdateLeaveRequestCommand { Id = id, UpdateLeaveRequestDTO = dto }, ct));

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new DeleteLeaveRequestCommand { Id = id }, ct));

    [HttpPost("{id:guid}/approve")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new ApproveLeaveRequestCommand { Id = id }, ct));

    [HttpPost("{id:guid}/reject")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Reject(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new RejectLeaveRequestCommand { Id = id }, ct));

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new CancelLeaveRequestCommand { Id = id }, ct));
}