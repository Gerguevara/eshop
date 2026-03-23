using catalogApi.Data;

namespace catalogApi.Products.GetProducts;

public class GetProductsHandler
{
    public Task<GetProductsResponse> Handle()
    {
        var products = CatalogInitialData.Products;
        return Task.FromResult(new GetProductsResponse(products));
    }
}
