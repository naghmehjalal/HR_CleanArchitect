//using Core.Application.Common.Results;
//using Core.Application.DTOs.HR.Employees.Employee;
//using Core.Application.Features.HRManager.Employees.Employee.Commands.CreateEmployee;
//using Core.Application.Features.HRManager.Employees.Employee.Commands.DeleteEmployee;
//using Core.Application.Features.HRManager.Employees.Employee.Commands.UpdateEmployee;
//using Core.Application.Features.HRManager.Employees.Employee.Queries.GetEmployeeById;
//using Core.Application.Features.HRManager.Employees.Employee.Queries.GetEmployeeList;
//using MediatR;
//using Microsoft.AspNetCore.Mvc;

//// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

//namespace WebAPI.Controllers.HR.Employees
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class EmployeeController : ControllerBase
//    {
//        private readonly IMediator _mediator;

//        public EmployeeController(IMediator mediator)
//        {
//            this._mediator = mediator;
//        }

//        // GET: api/<EmployeeController>
//        [HttpGet]
//        public async Task<ActionResult<IReadOnlyList<EmployeeListDTO>>> Get()
//        {
//            var employeeList = await _mediator.Send(new GetEmployeeListQuery());
//            if (employeeList == null || !employeeList.Any())
//                return NoContent();

//            return Ok(employeeList);
//        }

//        // GET api/<EmployeeController>/5
//        [HttpGet("{id:guid}")]
//        public async Task<ActionResult<EmployeeDetailsDTO>> Get(Guid id)
//        {
//            var employee = await _mediator.Send(new GetEmployeeByIdQuery { Id = id });
//            if (employee == null) return NoContent();
//            return Ok(employee);
//        }

//        // POST api/<EmployeeController>
//        [HttpPost]
//        public async Task<ActionResult<Result<Guid>>> Post([FromBody] CreateEmployeeDTO createEmployeeDTO)
//        {
//            var command = new CreateEmployeeCommand { CreateEmployeeDTO = createEmployeeDTO };
//            var response = await _mediator.Send(command);

//            return CreatedAtAction(nameof(Get), new { id = response.Value }, response);
//        }

//        // PUT api/<EmployeeController>/5
//        [HttpPut("{id:guid}")]
//        public async Task<ActionResult<Result>> Put(Guid id, [FromBody] UpdateEmployeeDTO updateEmployeeDTO)
//        {
//            var command = new UpdateEmployeeCommand { Id = id, UpdateEmployeeDTO = updateEmployeeDTO };
//            var response = await _mediator.Send(command);
//            if (!response.IsSuccess)
//                return BadRequest(response);

//            return NoContent();
//        }

//        // DELETE api/<EmployeeController>/5
//        [HttpDelete("{id:guid}")]
//        public async Task<ActionResult<Result>> Delete(Guid id)
//        {
//            var command = new DeleteEmployeeCommand { Id = id };
//            var response = await _mediator.Send(command);
//            if (!response.IsSuccess)
//                return BadRequest(response);
//            return NoContent();
//        }
//    }
//}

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