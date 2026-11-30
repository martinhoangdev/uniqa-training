using System.Net.Mail;
using Microsoft.Extensions.Logging;
using UsersApi.Core.Common;

namespace UsersApi.Core.Users;

/// <summary>Business rules for users. Controllers call this, never the repository.</summary>
public partial class UserService(IUserRepository users, TimeProvider timeProvider, ILogger<UserService> logger)
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 254;

    public async Task<Result<User>> GetAsync(int id, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(id, cancellationToken);
        return user is null ? NotFound(id).As<User>() : Result.Success(user);
    }

    public async Task<Result<PagedResult<User>>> ListAsync(int page, int pageSize, CancellationToken cancellationToken)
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

        if (errors.Count > 0)
        {
            return Result.Invalid(errors).As<PagedResult<User>>();
        }

        return Result.Success(await users.ListAsync(page, pageSize, cancellationToken));
    }

    public async Task<Result<User>> CreateAsync(CreateUserCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var (name, email, errors) = Normalize(command.Name, command.Email);
        if (errors.Count > 0)
        {
            return Result.Invalid(errors).As<User>();
        }

        if (await users.EmailExistsAsync(email, excludeId: null, cancellationToken))
        {
            return EmailTaken(email).As<User>();
        }

        var result = await users.AddAsync(
            new User
            {
                Email = email,
                Name = name,
                Role = command.Role ?? UserRole.User,
                CreatedAt = timeProvider.GetUtcNow(),
            },
            cancellationToken);

        if (result.IsSuccess)
        {
            LogUserCreated(logger, result.Value!.Id, result.Value.Role, command.CallerId);
        }

        return result;
    }

    public async Task<Result<User>> UpdateAsync(UpdateUserCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var (name, email, errors) = Normalize(command.Name, command.Email);
        if (errors.Count > 0)
        {
            return Result.Invalid(errors).As<User>();
        }

        if (await users.GetByIdAsync(command.Id, cancellationToken) is null)
        {
            return NotFound(command.Id).As<User>();
        }

        if (await users.EmailExistsAsync(email, command.Id, cancellationToken))
        {
            return EmailTaken(email).As<User>();
        }

        var result = await users.UpdateAsync(command.Id, name, email, cancellationToken);
        if (result.IsSuccess)
        {
            LogUserUpdated(logger, command.Id, command.CallerId);
        }

        return result;
    }

    /// <summary>
    /// Tells whether nobody else uses the email. The user <paramref name="excludeId"/> is ignored,
    /// so a form editing that user sees its own email as available.
    /// </summary>
    public async Task<Result<EmailAvailability>> CheckEmailAvailabilityAsync(
        string? rawEmail,
        int? excludeId,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();
        var email = NormalizeEmail(rawEmail, errors);
        if (errors.Count > 0)
        {
            return Result.Invalid(errors).As<EmailAvailability>();
        }

        if (excludeId is int id && await users.GetByIdAsync(id, cancellationToken) is null)
        {
            return NotFound(id).As<EmailAvailability>();
        }

        var taken = await users.EmailExistsAsync(email, excludeId, cancellationToken);
        return Result.Success(new EmailAvailability(email, Available: !taken));
    }

    public async Task<Result> DeleteAsync(int id, string? callerId, CancellationToken cancellationToken)
    {
        if (!await users.DeleteAsync(id, cancellationToken))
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

        if (name.Length == 0)
        {
            errors["name"] = ["Name is required."];
        }
        else if (name.Length > NameMaxLength)
        {
            errors["name"] = [$"Name must be at most {NameMaxLength} characters."];
        }

        var email = NormalizeEmail(rawEmail, errors);
        return (name, email, errors);
    }

    /// <summary>Trims and lowercases the email. Adds an error under "email" when it is missing or invalid.</summary>
    private static string NormalizeEmail(string? rawEmail, Dictionary<string, string[]> errors)
    {
        var email = rawEmail?.Trim().ToLowerInvariant() ?? string.Empty;

        if (email.Length == 0)
        {
            errors["email"] = ["Email is required."];
        }
        else if (email.Length > EmailMaxLength || !IsValidEmail(email))
        {
            errors["email"] = ["Email is not a valid address."];
        }

        return email;
    }

    private static bool IsValidEmail(string email) =>
        MailAddress.TryCreate(email, out var address) && address.Address == email;

    private static Result NotFound(int id) => Result.NotFound($"User {id} was not found.");

    private static Result EmailTaken(string email) => Result.Conflict($"Email {email} is already used.");

    [LoggerMessage(Level = LogLevel.Information, Message = "User {UserId} created with role {Role} by {CallerId}")]
    private static partial void LogUserCreated(ILogger logger, int userId, UserRole role, string? callerId);

    [LoggerMessage(Level = LogLevel.Information, Message = "User {UserId} updated by {CallerId}")]
    private static partial void LogUserUpdated(ILogger logger, int userId, string? callerId);

    [LoggerMessage(Level = LogLevel.Information, Message = "User {UserId} deleted by {CallerId}")]
    private static partial void LogUserDeleted(ILogger logger, int userId, string? callerId);
}
