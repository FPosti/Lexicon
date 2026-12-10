namespace Movie.Core.DTOs;

// Sidinformationen gör att klienten kan visa till exempel ”sida 2 av 10”.
public class PaginationMeta
{
    public int TotalItems { get; set; }
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; }
}

// T anger vad sidan innehåller, till exempel filmer eller skådespelare.
public class PagedResult<T>
{
    public IEnumerable<T> Data { get; set; }
    public PaginationMeta Meta { get; set; }

    public PagedResult(IEnumerable<T> data, int totalItems, PagingParameters paging)
    {
        Data = data;
        Meta = new PaginationMeta
        {
            TotalItems = totalItems,
            CurrentPage = paging.Page,
            PageSize = paging.PageSize,
            TotalPages = (int)Math.Ceiling(totalItems / (double)paging.PageSize)
        };
    }
}
