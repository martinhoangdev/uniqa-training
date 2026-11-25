namespace UsersApi.Core.Common;

/// <summary>One page of items with the total count across all pages.</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
