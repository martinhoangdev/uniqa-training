using System.Net.Mail;
using Microsoft.Extensions.Logging;
using UsersApi.Core.Common;
using UsersApi.Core.Groups;

namespace UsersApi.Core.Users;

/// <summary>Business rules for users. Controllers call this, never the repository.</summary>
public partial class UserService(
    IUserRepository users,
    IGroupRepository groups,
    TimeProvider timeProvider,
    ILogger<UserService> logger)
{
    private static readonly Dictionary<string, string> AllowedJobRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        ["tester"] = "tester",
        ["databaseAdministrator"] = "databaseAdministrator",
        ["devOps"] = "devOps",
        ["developer"] = "developer",
        ["manager"] = "manager",
    };

    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 254;

    public async Task<Result<User>> GetAsync(int id, CancellationToken cancellationToken)
    {
        var user = await users.UsersGetById(id, cancellationToken);
        return user is null ? NotFound(id).As<User>() : Result.Success(user);
    }

    public async Task<Result<PagedResult<User>>> ListAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        var errors = ValidatePage(page, pageSize);
        if (errors.Count > 0)
        {
            return Result.Invalid(errors).As<PagedResult<User>>();
        }

        return Result.Success(await users.UsersList(page, pageSize, cancellationToken));
    }

    public async Task<Result<User>> CreateAsync(CreateUserCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var (name, email, errors) = Normalize(command.Name, command.Email);
        var jobRole = NormalizeJobRole(command.JobRole ?? "tester");
        if (command.JobRole is not null && jobRole.Length == 0)
        {
            errors["jobRole"] = ["Job role is required."];
        }

        if (errors.Count > 0)
        {
            return Result.Invalid(errors).As<User>();
        }

        if (await users.UsersEmailExists(email, excludeId: null, cancellationToken))
        {
            return EmailTaken(email).As<User>();
        }

        var result = await users.UsersAdd(
            new User
            {
                Email = email,
                Name = name,
                Role = command.Role ?? UserRole.User,
                JobRole = jobRole,
                CreatedAt = timeProvider.GetUtcNow(),
            },
            cancellationToken);

        if (result.IsSuccess)
        {
            LogUserCreated(logger, result.Value!.Id, result.Value.Role, command.CallerId);
        }

        return result;
    }

    public async Task<Result<User>> UpdateJobRoleAsync(UpdateJobRoleCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var jobRole = NormalizeJobRole(command.JobRole);
        if (jobRole.Length == 0)
        {
            return Result.Invalid("jobRole", "Job role is required.").As<User>();
        }

        return await users.UsersUpdateJobRole(command.Id, jobRole, cancellationToken);
    }

    public async Task<Result<PagedResult<Group>>> ListGroupsAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        var errors = ValidatePage(page, pageSize);
        return errors.Count > 0
            ? Result.Invalid(errors).As<PagedResult<Group>>()
            : Result.Success(await groups.GroupsList(page, pageSize, cancellationToken));
    }

    public async Task<Result<Group>> GetGroupAsync(int id, CancellationToken cancellationToken)
    {
        var group = await groups.GroupsGetById(id, cancellationToken);
        return group is null ? GroupNotFound(id).As<Group>() : Result.Success(group);
    }

    public async Task<Result<Group>> CreateGroupAsync(CreateGroupCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var (name, jobRole, errors) = NormalizeGroup(command.Name, command.JobRole);
        return errors.Count > 0
            ? Result.Invalid(errors).As<Group>()
            : await groups.GroupsAdd(new Group { Name = name, JobRole = jobRole }, cancellationToken);
    }

    public async Task<Result<Group>> UpdateGroupAsync(UpdateGroupCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var (name, jobRole, errors) = NormalizeGroup(command.Name, command.JobRole);
        if (errors.Count > 0)
        {
            return Result.Invalid(errors).As<Group>();
        }

        return await groups.GroupsUpdate(command.Id, name, jobRole, cancellationToken);
    }

    public async Task<Result> DeleteGroupAsync(int id, CancellationToken cancellationToken) =>
        await groups.GroupsDelete(id, cancellationToken) ? Result.Ok() : GroupNotFound(id);

    public async Task<Result<PagedResult<User>>> ListGroupMembersAsync(
        int groupId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var errors = ValidatePage(page, pageSize);
        if (errors.Count > 0)
        {
            return Result.Invalid(errors).As<PagedResult<User>>();
        }

        var group = await groups.GroupsGetById(groupId, cancellationToken);
        return group is null
            ? GroupNotFound(groupId).As<PagedResult<User>>()
            : Result.Success(await groups.GroupsListUsers(group.JobRole, page, pageSize, cancellationToken));
    }

    public async Task<Result<PagedResult<Group>>> ListUserGroupsAsync(
        int userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var errors = ValidatePage(page, pageSize);
        if (errors.Count > 0)
        {
            return Result.Invalid(errors).As<PagedResult<Group>>();
        }

        var user = await users.UsersGetById(userId, cancellationToken);
        return user is null
            ? NotFound(userId).As<PagedResult<Group>>()
            : Result.Success(await groups.GroupsListForJobRole(user.JobRole, page, pageSize, cancellationToken));
    }

    public async Task<Result<User>> UpdateAsync(UpdateUserCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var (name, email, errors) = Normalize(command.Name, command.Email);
        if (errors.Count > 0)
        {
            return Result.Invalid(errors).As<User>();
        }

        if (await users.UsersGetById(command.Id, cancellationToken) is null)
        {
            return NotFound(command.Id).As<User>();
        }

        if (await users.UsersEmailExists(email, command.Id, cancellationToken))
        {
            return EmailTaken(email).As<User>();
        }

        var result = await users.UsersUpdate(command.Id, name, email, cancellationToken);
        if (result.IsSuccess)
        {
            LogUserUpdated(logger, command.Id, command.CallerId);
        }

        return result;
    }

    public async Task<Result> DeleteAsync(int id, string? callerId, CancellationToken cancellationToken)
    {
        if (!await users.UsersDelete(id, cancellationToken))
        {
            return NotFound(id);
        }

        LogUserDeleted(logger, id, callerId);
        return Result.Ok();
    }

    private static (string Name, string Email, Dictionary<string, string[]> Errors) Normalize(string? rawName, string? rawEmail)
    {
        var errors = new Dictionary<string, string[]>();
        var name = rawName?.Trim() ?? string.Empty;
        var email = rawEmail?.Trim().ToLowerInvariant() ?? string.Empty;

        if (name.Length == 0)
        {
            errors["name"] = ["Name is required."];
        }
        else if (name.Length > NameMaxLength)
        {
            errors["name"] = [$"Name must be at most {NameMaxLength} characters."];
        }

        if (email.Length == 0)
        {
            errors["email"] = ["Email is required."];
        }
        else if (email.Length > EmailMaxLength || !IsValidEmail(email))
        {
            errors["email"] = ["Email is not a valid address."];
        }

        return (name, email, errors);
    }

    private static bool IsValidEmail(string email) =>
        MailAddress.TryCreate(email, out var address) && address.Address == email;

    private static Dictionary<string, string[]> ValidatePage(int page, int pageSize)
    {
        var errors = new Dictionary<string, string[]>();
        if (page < 1)
        {
            errors["page"] = ["Page must be 1 or greater."];
        }

        if (pageSize is < 1 or > MaxPageSize)
        {
            errors["pageSize"] = [$"Page size must be between 1 and {MaxPageSize}."];
        }

        return errors;
    }

    private static (string Name, string JobRole, Dictionary<string, string[]> Errors) NormalizeGroup(
        string? rawName,
        string? rawJobRole)
    {
        var errors = new Dictionary<string, string[]>();
        var name = rawName?.Trim() ?? string.Empty;
        var jobRole = NormalizeJobRole(rawJobRole);
        if (name.Length == 0)
        {
            errors["name"] = ["Name is required."];
        }

        if (jobRole.Length == 0)
        {
            errors["jobRole"] = ["Job role is required."];
        }

        return (name, jobRole, errors);
    }

    private static string NormalizeJobRole(string? value) =>
        value is not null && AllowedJobRoles.TryGetValue(value.Trim(), out var normalized) ? normalized : string.Empty;

    public Task<Result<User>> UsersGetById(int id, CancellationToken cancellationToken) =>
        GetAsync(id, cancellationToken);

    public Task<Result<PagedResult<User>>> UsersList(int page, int pageSize, CancellationToken cancellationToken) =>
        ListAsync(page, pageSize, cancellationToken);

    public Task<Result<User>> UsersCreate(CreateUserCommand command, CancellationToken cancellationToken) =>
        CreateAsync(command, cancellationToken);

    public Task<Result<User>> UsersUpdate(UpdateUserCommand command, CancellationToken cancellationToken) =>
        UpdateAsync(command, cancellationToken);

    public Task<Result<User>> UsersUpdateJobRole(UpdateJobRoleCommand command, CancellationToken cancellationToken) =>
        UpdateJobRoleAsync(command, cancellationToken);

    public Task<Result> UsersDelete(int id, string? callerId, CancellationToken cancellationToken) =>
        DeleteAsync(id, callerId, cancellationToken);

    public Task<Result<PagedResult<Group>>> GroupsList(int page, int pageSize, CancellationToken cancellationToken) =>
        ListGroupsAsync(page, pageSize, cancellationToken);

    public Task<Result<Group>> GroupsGetById(int id, CancellationToken cancellationToken) =>
        GetGroupAsync(id, cancellationToken);

    public Task<Result<Group>> GroupsCreate(CreateGroupCommand command, CancellationToken cancellationToken) =>
        CreateGroupAsync(command, cancellationToken);

    public Task<Result<Group>> GroupsUpdate(UpdateGroupCommand command, CancellationToken cancellationToken) =>
        UpdateGroupAsync(command, cancellationToken);

    public Task<Result> GroupsDelete(int id, CancellationToken cancellationToken) =>
        DeleteGroupAsync(id, cancellationToken);

    public Task<Result<PagedResult<User>>> GroupsListUsers(
        int groupId,
        int page,
        int pageSize,
        CancellationToken cancellationToken) =>
        ListGroupMembersAsync(groupId, page, pageSize, cancellationToken);

    public Task<Result<PagedResult<Group>>> UsersListGroups(
        int userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken) =>
        ListUserGroupsAsync(userId, page, pageSize, cancellationToken);

    private static Result NotFound(int id) => Result.NotFound($"User {id} was not found.");

    private static Result GroupNotFound(int id) => Result.NotFound($"Group {id} was not found.");

    private static Result EmailTaken(string email) => Result.Conflict($"Email {email} is already used.");

    [LoggerMessage(Level = LogLevel.Information, Message = "User {UserId} created with role {Role} by {CallerId}")]
    private static partial void LogUserCreated(ILogger logger, int userId, UserRole role, string? callerId);

    [LoggerMessage(Level = LogLevel.Information, Message = "User {UserId} updated by {CallerId}")]
    private static partial void LogUserUpdated(ILogger logger, int userId, string? callerId);

    [LoggerMessage(Level = LogLevel.Information, Message = "User {UserId} deleted by {CallerId}")]
    private static partial void LogUserDeleted(ILogger logger, int userId, string? callerId);
}
