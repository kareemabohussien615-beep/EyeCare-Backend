using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Common.Responses;

public static class PagingExtensions
{
    /// <summary>Counts and loads one page. The query must already be ordered.</summary>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query, PageRequest request, CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return PagedResult<T>.Create(items, request.Page, request.PageSize, totalCount);
    }
}
