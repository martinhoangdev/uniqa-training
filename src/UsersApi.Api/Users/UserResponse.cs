using UsersApi.Core.Common;
using UsersApi.Core.Users;

namespace UsersApi.Api.Users;

/// <summary>User as returned by the API.</summary>
public sealed record UserResponse(int Id, string Email, string Name, UserRole Role, string JobRole, DateTimeOffset CreatedAt)
{
    public static UserResponse From(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return new(user.Id, user.Email, user.Name, user.Role, user.JobRole, user.CreatedAt);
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
