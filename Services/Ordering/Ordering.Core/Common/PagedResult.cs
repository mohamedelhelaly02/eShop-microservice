using Ordering.Core.Entities;

namespace Ordering.Core.Common;

public sealed class PagedResult<T> where T : EntityBase
{
    public IReadOnlyList<T> Data { get; set; } = [];

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    public bool HasNextPage => PageNumber < TotalPages;

    public bool HasPreviousPage => PageNumber > 1;
}
