namespace Catalog.Core.Specs;

public class PagedResponse<T> where T : class
{
    public IReadOnlyList<T> Data { get; init; } = [];
    public MetaData Meta { get; init; }

    public class MetaData
    {
        public int PageNumber { get; init; }
        public int PageSize { get; init; }
        public long Count { get; init; }
        public int TotalPages { get; init; }
        public bool HasNextPage => PageNumber < TotalPages;
        public bool HasPreviousPage => PageNumber > 1;
    }
}
