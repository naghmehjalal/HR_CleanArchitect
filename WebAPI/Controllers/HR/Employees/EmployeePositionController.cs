using Core.Application.Common.Results;
using Core.Application.DTOs.HR.Employees.Employee;
using Core.Application.DTOs.HR.Employees.EmployeePosition;
using Core.Application.Features.HRManager.Employees.Employee.Commands.CreateEmployee;
using Core.Application.Features.HRManager.Employees.Employee.Commands.DeleteEmployee;
using Core.Application.Features.HRManager.Employees.Employee.Commands.UpdateEmployee;
using Core.Application.Features.HRManager.Employees.Employee.Queries.GetEmployeeById;
using Core.Application.Features.HRManager.Employees.Employee.Queries.GetEmployeeList;
using Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.CreateEmployeePosition;
using Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.DeleteEmployeePosition;
using Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.UpdateEmployeePosition;
using Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeeListPosition;
using Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeePositionById;
using MediatR;
using Microsoft.AspNetCore.Mvc;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers.HR.Employees
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeePositionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EmployeePositionController (IMediator mediator)
        {
            this._mediator = mediator;
        }

        // GET: api/<EmployeePositionController>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<EmployeePositionListDTO>>> Get()
        {
            var employeePositionList = await _mediator.Send(new GetEmployeePositionListQuery ());
            if (employeePositionList == null || !employeePositionList.Any())
                return NoContent();

            return Ok(employeePositionList);
        }

        // GET api/<EmployeePositionController>/5
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<EmployeePositionDetailsDTO>> Get(Guid id)
        {
            var employeePosition = await _mediator.Send(new GetEmployeePositionByIdQuery { Id = id });
            if (employeePosition == null) return NoContent();
            return Ok(employeePosition);
        }

        // POST api/<EmployeePositionController>
        [HttpPost]
        public async Task<ActionResult<Result<Guid>>> Post([FromBody] CreateEmployeePositionDTO createEmployeePositionDTO)
        {
            var command = new CreateEmployeePositionCommand { CreateEmployeePositionDTO = createEmployeePositionDTO };
            var response = await _mediator.Send(command);

            return CreatedAtAction(nameof(Get), new { id = response.Value }, response);
        }

        // PUT api/<EmployeePositionController>/5
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Result>> Put(Guid id, [FromBody] UpdateEmployeePositionDTO updateEmployeePositionDTO)
        {
            var command = new UpdateEmployeePositionCommand { Id = id, UpdateEmployeePositionDTO = updateEmployeePositionDTO };
            var response = await _mediator.Send(command);
            if (!response.IsSuccess)
                return BadRequest(response);

            return NoContent();
        }

        // DELETE api/<EmployeePositionController>/5
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<Result>> Delete(Guid id)
        {
            var command = new DeleteEmployeePositionCommand { Id = id };
            var response = await _mediator.Send(command);
            if (!response.IsSuccess)
                return BadRequest(response);
            return NoContent();
        }
    }
}
