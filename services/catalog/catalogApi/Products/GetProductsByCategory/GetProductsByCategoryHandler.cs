using BuildingBlocks.CQRS;
using catalogApi.Data;
using catalogApi.Models;

namespace catalogApi.Products.GetProductsByCategory;

public class GetProductsByCategoryHandler : IQueryHandler<GetProductsByCategoryQuery, GetProductsByCategoryResponse>
{
    public async Task<GetProductsByCategoryResponse> Handle(GetProductsByCategoryQuery query, CancellationToken cancellationToken)
    {
        var products = CatalogInitialData.Products
            .Where(p => p.Categories.Contains(query.Category, StringComparer.OrdinalIgnoreCase))
            .ToList();

        return new GetProductsByCategoryResponse(products);
    }
}

public record GetProductsByCategoryQuery(string Category) : IQuery<GetProductsByCategoryResponse>;

public record GetProductsByCategoryResponse(IEnumerable<Product> Products);
