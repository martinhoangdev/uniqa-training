using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UsersApi.Api.Auth;
using UsersApi.Api.Errors;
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
    public async Task<IActionResult> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = UserService.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await service.ListAsync(page, pageSize, cancellationToken);
        return this.ToActionResult(result, value => Ok(UserPageResponse.From(value)));
    }

    [HttpGet("{id:int}", Name = nameof(GetById))]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await service.GetAsync(id, cancellationToken);
        return this.ToActionResult(result, user => Ok(UserResponse.From(user)));
    }

    [HttpPost]
    [Authorize(Policy = Policies.UsersWrite)]
    [ProducesResponseType<UserResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateUserRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var result = await service.CreateAsync(request.ToCommand(CallerId), cancellationToken);
        return this.ToActionResult(result, user =>
            CreatedAtAction(nameof(GetById), new { id = user.Id }, UserResponse.From(user)));
    }

    [HttpPost("batch")]
    [Authorize(Policy = Policies.UsersWrite)]
    [ProducesResponseType<UserBatchResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateBatch(CreateUsersBatchRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var result = await service.CreateBatchAsync(request.ToCommands(CallerId), CallerId, cancellationToken);
        return this.ToActionResult(result, users =>
            StatusCode(StatusCodes.Status201Created, UserBatchResponse.From(users)));
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.UsersWrite)]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var result = await service.UpdateAsync(request.ToCommand(id, CallerId), cancellationToken);
        return this.ToActionResult(result, user => Ok(UserResponse.From(user)));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.UsersWrite)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await service.DeleteAsync(id, CallerId, cancellationToken);
        return this.ToActionResult(result, NoContent);
    }
}
