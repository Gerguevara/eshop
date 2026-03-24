using BuildingBlocks.CQRS;
using catalogApi.Data;
using catalogApi.Models;

namespace catalogApi.Products.GetProducts;

public class GetProductsHandler : IQueryHandler<GetProductsQuery, GetProductsResponse>
{
    public async Task<GetProductsResponse> Handle(GetProductsQuery query, CancellationToken cancellationToken)
    {
        var products = CatalogInitialData.Products;
        return new GetProductsResponse(products);
    }
}

public record GetProductsQuery() : IQuery<GetProductsResponse>;

public record GetProductsResponse(IEnumerable<Product> Products);
