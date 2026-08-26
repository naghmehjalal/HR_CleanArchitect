using Core.Application.Common.Results;
using Core.Application.DTOs.HR.Leaves.LeaveRequest;
using Core.Application.DTOs.HR.Leaves.LeaveType;
using Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.CreateLeaveRequest;
using Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.DeleteLeaveRequest;
using Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.UpdateLeaveRequest;
using Core.Application.Features.HRManager.Leaves.LeaveRequest.Queries.GetLeaveRequestById;
using Core.Application.Features.HRManager.Leaves.LeaveRequest.Queries.GetLeaveRequestList;
using Core.Application.Features.HRManager.Leaves.LeaveType.Commands.CreateLeaveType;
using Core.Application.Features.HRManager.Leaves.LeaveType.Commands.DeleteLeaveType;
using Core.Application.Features.HRManager.Leaves.LeaveType.Commands.UpdateLeaveType;
using Core.Application.Features.HRManager.Leaves.LeaveType.Queries.GetLeaveTypeById;
using Core.Application.Features.HRManager.Leaves.LeaveType.Queries.GetLeaveTypeList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers.HR.Leaves
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveRequestController : ControllerBase
    {
        private readonly IMediator _mediator;
        public LeaveRequestController(IMediator mediator)
        {
            this._mediator = mediator;
        }

        // GET: api/<LeaveRequestController>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<LeaveRequestListDTO>>> Get()
        {
            var leaveList = await _mediator.Send(new GetLeaveRequestListQuery());
            if (leaveList == null || !leaveList.Any())
                return NoContent();

            return Ok(leaveList);
        }

        // GET api/<LeaveRequestController>/5
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<LeaveRequestDetailsDTO>> Get(Guid id)
        {
            var leave = await _mediator.Send(new GetLeaveRequestByIdQuery { Id = id });
            if (leave == null)
                return NotFound();
            return Ok(leave);
        }

        // POST api/<LeaveRequestController>
        [HttpPost]
        [HttpPost]
        public async Task<ActionResult<Result<Guid>>> Post([FromBody] CreateLeaveRequestDTO createLeaveRequestDTO)
        {
            var command = new CreateLeaveRequestCommand { CreateLeaveRequestDTO = createLeaveRequestDTO };
            var response = await _mediator.Send(command);
            return CreatedAtAction(nameof(Get), new { id = response.Value }, response);
        }

        // PUT api/<LeaveRequestController>/5
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Result>> Put(Guid id, [FromBody] UpdateLeaveRequestDTO updateLeaveRequestDTO)
        {
            var command = new UpdateLeaveRequestCommand { Id = id, UpdateLeaveRequestDTO = updateLeaveRequestDTO };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        // DELETE api/<LeaveRequestController>/5
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<Result>> Delete(Guid id)
        {
            var command = new DeleteLeaveRequestCommand { Id = id };
            var response = await _mediator.Send(command);

            if (!response.IsSuccess)
                return BadRequest(response);

            return NoContent();
        }
    }
}
