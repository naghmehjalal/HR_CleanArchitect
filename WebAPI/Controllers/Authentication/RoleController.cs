// WebAPI/Controllers/Authentication/RoleController.cs
using Core.Application.DTOs.Identity.Role;
using Core.Application.Features.Identity.Roles.Commands.CreateRole;
using Core.Application.Features.Identity.Roles.Commands.DeleteRole;
using Core.Application.Features.Identity.Roles.Commands.UpdateRole;
using Core.Application.Features.Identity.Roles.Queries.GetRoleById;
using Core.Application.Features.Identity.Roles.Queries.GetRoleList;
using Infrastructure.Identity.Constant;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers;

[Route("api/Authentication/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public class RoleController(IMediator mediator) : ApiControllerBase(mediator)
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Mediator.Send(new GetRoleListQuery(), ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new GetRoleByIdQuery { Id = id }, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoleDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(new CreateRoleCommand { CreateRoleDTO = dto }, ct));

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateRoleDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(new UpdateRoleCommand { UpdateRoleDTO = dto }, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new DeleteRoleCommand { Id = id }, ct));
}