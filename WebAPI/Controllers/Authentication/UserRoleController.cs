using Core.Application.DTOs.Identity.Role;
using Core.Application.Features.Identity.UserRoles.Commands.AssignRoles;
using Core.Application.Features.Identity.UserRoles.Queries.GetUserRoles;
using Infrastructure.Identity.Constant;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers;

[Route("api/Authentication/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public class UserRoleController(IMediator mediator) : ApiControllerBase(mediator)
{
    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> Get(Guid userId, CancellationToken ct)
        => HandleResult(await Mediator.Send(new GetUserRolesQuery { UserId = userId }, ct));

    [HttpPut]
    public async Task<IActionResult> Assign([FromBody] AssignRolesDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(new AssignRolesCommand { AssignRolesDTO = dto }, ct));
}