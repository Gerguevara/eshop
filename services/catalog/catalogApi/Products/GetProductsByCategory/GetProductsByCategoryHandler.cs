using catalogApi.Data;

namespace catalogApi.Products.GetProductsByCategory;

public class GetProductsByCategoryHandler
{
    public Task<GetProductsByCategoryResponse> Handle(string category)
    {
        var products = CatalogInitialData.Products
            .Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Task.FromResult(new GetProductsByCategoryResponse(products));
    }
}
