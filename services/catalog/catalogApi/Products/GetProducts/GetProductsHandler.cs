using BuildingBlocks.CQRS;
using catalogApi.Models;
using Marten;
using Marten.Pagination;

namespace catalogApi.Products.GetProducts;

public class GetProductsHandler(IDocumentSession session) : IQueryHandler<GetProductsQuery, GetProductsResponse>
{
    public async Task<GetProductsResponse> Handle(GetProductsQuery query, CancellationToken cancellationToken)
    {
        // Build base query with no tracking for read-only operations
        var baseQuery = session.Query<Product>();

        // Apply sorting
        var sortedQuery = query.SortBy?.ToLower() switch
        {
            "name" => query.IsDescending ? baseQuery.OrderByDescending(p => p.Name) : baseQuery.OrderBy(p => p.Name),
            "price" => query.IsDescending ? baseQuery.OrderByDescending(p => p.Price) : baseQuery.OrderBy(p => p.Price),
            _ => baseQuery.OrderBy(p => p.Id) // Default sorting
        };

        // Get total count before pagination
        var totalCount = await sortedQuery.CountAsync(cancellationToken);

        // Apply pagination
        var products = await sortedQuery
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        // Calculate total pages
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        return new GetProductsResponse(
            Products: products,
            Page: query.Page,
            PageSize: query.PageSize,
            TotalCount: totalCount,
            TotalPages: totalPages
        );
    }
}

public record GetProductsQuery(
    int Page = 1,
    int PageSize = 10,
    string? SortBy = null,
    bool IsDescending = false
) : IQuery<GetProductsResponse>;

public record GetProductsResponse(
    IEnumerable<Product> Products,
    int Page,
    int PageSize,
    long TotalCount,
    int TotalPages
);
