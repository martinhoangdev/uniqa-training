using UsersApi.Core.Common;
using UsersApi.Core.Groups;

namespace UsersApi.Api.Groups;

public sealed record GroupResponse(int Id, string Name, string JobRole)
{
    public static GroupResponse From(Group group)
    {
        ArgumentNullException.ThrowIfNull(group);
        return new(group.Id, group.Name, group.JobRole);
    }
}

public sealed record GroupPageResponse(IReadOnlyList<GroupResponse> Items, int Page, int PageSize, int TotalCount)
{
    public static GroupPageResponse From(PagedResult<Group> page)
    {
        ArgumentNullException.ThrowIfNull(page);
        return new(page.Items.Select(GroupResponse.From).ToList(), page.Page, page.PageSize, page.TotalCount);
    }
}
