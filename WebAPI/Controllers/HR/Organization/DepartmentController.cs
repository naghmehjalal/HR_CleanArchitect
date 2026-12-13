using Core.Application.DTOs.HR.Organization.Department;
using Core.Application.Features.HRManager.Organization.Department.Commands.CreateDepartment;
using Core.Application.Features.HRManager.Organization.Department.Commands.DeleteDepartment;
using Core.Application.Features.HRManager.Organization.Department.Commands.UpdateDepartment;
using Core.Application.Features.HRManager.Organization.Department.Queries.GetDepartmentById;
using Core.Application.Features.HRManager.Organization.Department.Queries.GetDepartmentList;
using Core.Application.Features.HRManager.Organization.Department.Queries.SearchDepartment;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Extensions;

namespace WebAPI.Controllers.HR.Organization;

public class DepartmentController(IMediator mediator) : ApiControllerBase(mediator)
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<DepartmentListDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Mediator.Send(new GetDepartmentListQuery(), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DepartmentDetailsDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new GetDepartmentByIdQuery { Id = id }, ct));

    [HttpGet("search")]
    [ProducesResponseType(typeof(IReadOnlyList<DepartmentListDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] string? term, CancellationToken ct)
      => Ok(await Mediator.Send(new SearchDepartmentsQuery { Term = term }, ct));


    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentDTO dto, CancellationToken ct)
    {
        var result = await Mediator.Send(new CreateDepartmentCommand { CreateDepartmentDTO = dto }, ct);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value }, result.Value)
            : result.ToProblem();
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateDepartmentDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new UpdateDepartmentCommand { Id = id, UpdateDepartmentDTO = dto }, ct));

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new DeleteDepartmentCommand { Id = id }, ct));

    
}