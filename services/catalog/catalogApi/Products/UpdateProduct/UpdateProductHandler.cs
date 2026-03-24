using BuildingBlocks.CQRS;
using catalogApi.Data;
using catalogApi.Exceptions;

namespace catalogApi.Products.UpdateProduct;

public class UpdateProductHandler : ICommandHandler<UpdateProductCommand, UpdateProductResponse>
{
    public async Task<UpdateProductResponse> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var product = CatalogInitialData.Products.FirstOrDefault(p => p.Id == command.Id);
        
        if (product is null)
        {
            throw new ProductNotFoundException(command.Id);
        }

        product.Name = command.Name;
        product.Categories = command.Categories;
        product.Description = command.Description;
        product.ImageFile = command.ImageFile;
        product.Price = command.Price;

        return new UpdateProductResponse(true);
    }
}

public record UpdateProductCommand(
    Guid Id,
    string Name,
    List<string> Categories,
    string Description,
    string ImageFile,
    decimal Price
) : ICommand<UpdateProductResponse>;

public record UpdateProductResponse(bool IsSuccess);
