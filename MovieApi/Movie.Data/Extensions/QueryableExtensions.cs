using Microsoft.EntityFrameworkCore;
using Movie.Core.DTOs;

namespace Movie.Data.Extensions;

public static class QueryableExtensions
{
    // Räkna först alla träffar. Använd sedan Skip och Take för att hämta den valda sidan.
    public static async Task<(List<T> Items, int TotalItems)> ToPageAsync<T>(
        this IQueryable<T> query, PagingParameters paging)
    {
        var totalItems = await query.CountAsync();

        var offset = (paging.Page - 1L) * paging.PageSize;
        // En sida efter sista träffen är tom men behåller det riktiga totalantalet.
        if (offset >= totalItems)
        {
            return ([], totalItems);
        }

        var items = await query
            .Skip((int)offset)
            .Take(paging.PageSize)
            .ToListAsync();

        return (items, totalItems);
    }
}
