using UsersApi.Core.Common;
using UsersApi.Core.Users;

namespace UsersApi.Api.Users;

/// <summary>User as returned by the API.</summary>
public sealed record UserResponse(int Id, string Email, string Name, UserRole Role, DateTimeOffset CreatedAt)
{
    public static UserResponse From(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return new(user.Id, user.Email, user.Name, user.Role, user.CreatedAt);
    }
}

/// <summary>One page of users.</summary>
public sealed record UserPageResponse(IReadOnlyList<UserResponse> Items, int Page, int PageSize, int TotalCount)
{
    public static UserPageResponse From(PagedResult<User> page)
    {
        ArgumentNullException.ThrowIfNull(page);
        return new(page.Items.Select(UserResponse.From).ToList(), page.Page, page.PageSize, page.TotalCount);
    }
}

/// <summary>Answer of GET /v1/users/email-availability.</summary>
public sealed record EmailAvailabilityResponse(string Email, bool Available)
{
    public static EmailAvailabilityResponse From(EmailAvailability availability)
    {
        ArgumentNullException.ThrowIfNull(availability);
        return new(availability.Email, availability.Available);
    }
}
