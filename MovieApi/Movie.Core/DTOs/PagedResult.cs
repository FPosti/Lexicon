namespace Movie.Core.DTOs;

/// <summary>
/// Information about the pages, so that a client can show for example "page 2 of 10".
/// </summary>
// Sidinformationen gör att klienten kan visa till exempel ”sida 2 av 10”.
public class PaginationMeta
{
    /// <summary>How many items there are in total, on all pages.</summary>
    public int TotalItems { get; set; }

    /// <summary>The number of the page you got. The first page is 1.</summary>
    public int CurrentPage { get; set; }

    /// <summary>How many pages there are in total.</summary>
    public int TotalPages { get; set; }

    /// <summary>The largest number of items on one page.</summary>
    public int PageSize { get; set; }
}

/// <summary>
/// One page of items, plus information about the pages.
/// </summary>
/// <typeparam name="T">What the page contains, for example movies or actors.</typeparam>
// T anger vad sidan innehåller, till exempel filmer eller skådespelare.
public class PagedResult<T>
{
    /// <summary>The items on this page.</summary>
    public IEnumerable<T> Data { get; set; }

    /// <summary>Information about the pages.</summary>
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
