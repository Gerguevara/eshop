using catalogApi.Data;
using catalogApi.Exceptions;

namespace catalogApi.Products.DeleteProduct;

public class DeleteProductHandler
{
    public Task<DeleteProductResponse> Handle(Guid id)
    {
        var product = CatalogInitialData.Products.FirstOrDefault(p => p.Id == id);
        
        if (product is null)
        {
            throw new ProductNotFoundException(id);
        }

        CatalogInitialData.Products.Remove(product);

        return Task.FromResult(new DeleteProductResponse(true));
    }
}
