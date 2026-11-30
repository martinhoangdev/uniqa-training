using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UsersApi.Api.Auth;
using UsersApi.Api.Errors;
using UsersApi.Api.Users;
using UsersApi.Core.Users;

namespace UsersApi.Api.Groups;

[ApiController]
[Route("v1/groups")]
[Authorize(Policy = Policies.UsersRead)]
public sealed class GroupsController(UserService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<GroupPageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GroupsList(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = UserService.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await service.GroupsList(page, pageSize, cancellationToken);
        return this.ToActionResult(result, value => Ok(GroupPageResponse.From(value)));
    }

    [HttpGet("{id:int}", Name = nameof(GroupsGetById))]
    [ProducesResponseType<GroupResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GroupsGetById(int id, CancellationToken cancellationToken)
    {
        var result = await service.GroupsGetById(id, cancellationToken);
        return this.ToActionResult(result, group => Ok(GroupResponse.From(group)));
    }

    [HttpGet("{id:int}/members")]
    [HttpGet("{id:int}/users")]
    [ProducesResponseType<UserPageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GroupsListUsers(
        int id,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = UserService.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await service.GroupsListUsers(id, page, pageSize, cancellationToken);
        return this.ToActionResult(result, value => Ok(UserPageResponse.From(value)));
    }

    [HttpPost]
    [Authorize(Policy = Policies.UsersWrite)]
    [ProducesResponseType<GroupResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GroupsCreate(CreateGroupRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var result = await service.GroupsCreate(request.ToCommand(), cancellationToken);
        return this.ToActionResult(result, group =>
            CreatedAtAction(nameof(GroupsGetById), new { id = group.Id }, GroupResponse.From(group)));
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.UsersWrite)]
    [ProducesResponseType<GroupResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GroupsUpdate(int id, UpdateGroupRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var result = await service.GroupsUpdate(request.ToCommand(id), cancellationToken);
        return this.ToActionResult(result, group => Ok(GroupResponse.From(group)));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.UsersWrite)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GroupsDelete(int id, CancellationToken cancellationToken)
    {
        var result = await service.GroupsDelete(id, cancellationToken);
        return this.ToActionResult(result, NoContent);
    }
}
