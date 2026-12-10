namespace Catalog.Core.Specs;

// 50 // 50 / 10 = 5 // 5 pages // pageNumber = 3 ==> skip 20 product //  (3 - 1) * 10 // (pageNumber - 1) * pageSize
public class CatalogQueryFilter
{
    private const int MAX_PAGE_SIZE = 50;
    public int PageNumber { get; set; } = 1;
    private int _pageSize = 10;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MAX_PAGE_SIZE ? MAX_PAGE_SIZE : value;
    }

    public string SortBy { get; set; } = string.Empty;
    public string Search { get; set; } = string.Empty;
    public string BrandId { get; set; } = string.Empty;
    public string TypeId { get; set; } = string.Empty;
}
