using BuildingBlocks.CQRS;
using catalogApi.Models;
using Marten;
using Marten.Pagination;

namespace catalogApi.Products.GetProductsByCategory;

public class GetProductsByCategoryHandler(IDocumentSession session) : IQueryHandler<GetProductsByCategoryQuery, GetProductsByCategoryResponse>
{
    public async Task<GetProductsByCategoryResponse> Handle(GetProductsByCategoryQuery query, CancellationToken cancellationToken)
    {
        // Build base query with category filter (no tracking for read-only)
        var baseQuery = session.Query<Product>()
            .Where(p => p.Categories.Contains(query.Category));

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

        return new GetProductsByCategoryResponse(
            Products: products,
            Category: query.Category,
            Page: query.Page,
            PageSize: query.PageSize,
            TotalCount: totalCount,
            TotalPages: totalPages
        );
    }
}

public record GetProductsByCategoryQuery(
    string Category,
    int Page = 1,
    int PageSize = 10,
    string? SortBy = null,
    bool IsDescending = false
) : IQuery<GetProductsByCategoryResponse>;

public record GetProductsByCategoryResponse(
    IEnumerable<Product> Products,
    string Category,
    int Page,
    int PageSize,
    long TotalCount,
    int TotalPages
);
