using catalogApi.Data;
using catalogApi.Exceptions;

namespace catalogApi.Products.UpdateProduct;

public class UpdateProductHandler
{
    public Task<UpdateProductResponse> Handle(UpdateProductRequest request)
    {
        var product = CatalogInitialData.Products.FirstOrDefault(p => p.Id == request.Id);
        
        if (product is null)
        {
            throw new ProductNotFoundException(request.Id);
        }

        product.Name = request.Name;
        product.Categories = new List<string> { request.Category };
        product.Description = request.Description;
        product.ImageFile = request.ImageFile;
        product.Price = request.Price;

        return Task.FromResult(new UpdateProductResponse(true));
    }
}
