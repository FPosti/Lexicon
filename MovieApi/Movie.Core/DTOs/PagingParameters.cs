using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs;

/// <summary>
/// Which page you want, and how many items per page.
/// </summary>
// Exempel: ?page=3&pageSize=20 betyder att klienten vill ha den tredje sidan.
public class PagingParameters
{
    private const int MaxPageSize = 100;
    private int _pageSize = 10;                 // Standard är 10 per sida.

    /// <summary>The page you want. The first page is 1, which is also the default.</summary>
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;          // Börja på sida 1 om klienten utelämnar page.

    /// <summary>How many items per page. The default is 10 and the largest is 100.</summary>
    [Range(1, int.MaxValue)]
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value;   // Större sidstorlekar begränsas till maxgränsen.
    }
}
