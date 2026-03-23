using catalogApi.Data;
using catalogApi.Exceptions;

namespace catalogApi.Products.GetProductById;

public class GetProductByIdHandler
{
    public Task<GetProductByIdResponse> Handle(Guid id)
    {
        var product = CatalogInitialData.Products.FirstOrDefault(p => p.Id == id);
        
        if (product is null)
        {
            throw new ProductNotFoundException(id);
        }

        return Task.FromResult(new GetProductByIdResponse(product));
    }
}
