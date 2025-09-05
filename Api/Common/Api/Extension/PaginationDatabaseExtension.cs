using Api.Common.Api.Requests;
using Microsoft.EntityFrameworkCore;

namespace Api.Common.Api.Extension;

public static class PaginationDatabaseExtension
{
    public static async Task<PagedList<TResponse>> ToPagedListAsync<TRequest, TResponse>(
        this IQueryable<TResponse> query,
        TRequest request,
        CancellationToken cancellationToken = default
    ) where TRequest : IPagedRequest
    {

        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual( request.Page, 0);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(request.PageSize, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(request.PageSize, IPagedRequest.MaxPageSize);

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip(( request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedList<TResponse>(items, request.Page, request.PageSize, totalItems);
    }
}

public record PagedList<T>(List<T> Items, int Page, int PageSize, int TotalItems)
{
    public bool HasNextPage => Page * PageSize < TotalItems;
    public bool HasPreviousPage => Page > 1;
}
