using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UsersApi.Api.Auth;
using UsersApi.Api.Errors;
using UsersApi.Api.Groups;
using UsersApi.Core.Users;

namespace UsersApi.Api.Users;

/// <summary>HTTP layer for users. Only binding and status codes, no business rules.</summary>
[ApiController]
[Route("v1/users")]
[Authorize(Policy = Policies.UsersRead)]
public sealed class UsersController(UserService service) : ControllerBase
{
    private string? CallerId => User.FindFirst("sub")?.Value;

    [HttpGet]
    [ProducesResponseType<UserPageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UsersList(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = UserService.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await service.UsersList(page, pageSize, cancellationToken);
        return this.ToActionResult(result, value => Ok(UserPageResponse.From(value)));
    }

    [HttpGet("{id:int}", Name = nameof(UsersGetById))]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UsersGetById(int id, CancellationToken cancellationToken)
    {
        var result = await service.UsersGetById(id, cancellationToken);
        return this.ToActionResult(result, user => Ok(UserResponse.From(user)));
    }

    [HttpPost]
    [Authorize(Policy = Policies.UsersWrite)]
    [ProducesResponseType<UserResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UsersCreate(CreateUserRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var result = await service.UsersCreate(request.ToCommand(CallerId), cancellationToken);
        return this.ToActionResult(result, user =>
            CreatedAtAction(nameof(UsersGetById), new { id = user.Id }, UserResponse.From(user)));
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.UsersWrite)]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UsersUpdate(int id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var result = await service.UsersUpdate(request.ToCommand(id, CallerId), cancellationToken);
        return this.ToActionResult(result, user => Ok(UserResponse.From(user)));
    }

    [HttpPut("{id:int}/job-role")]
    [Authorize(Policy = Policies.UsersWrite)]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UsersUpdateJobRole(
        int id,
        UpdateJobRoleRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var result = await service.UsersUpdateJobRole(request.ToCommand(id), cancellationToken);
        return this.ToActionResult(result, user => Ok(UserResponse.From(user)));
    }

    [HttpGet("{id:int}/groups")]
    [ProducesResponseType<GroupPageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UsersListGroups(
        int id,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = UserService.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await service.UsersListGroups(id, page, pageSize, cancellationToken);
        return this.ToActionResult(result, value => Ok(GroupPageResponse.From(value)));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.UsersWrite)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UsersDelete(int id, CancellationToken cancellationToken)
    {
        var result = await service.UsersDelete(id, CallerId, cancellationToken);
        return this.ToActionResult(result, NoContent);
    }
}
