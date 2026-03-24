using BuildingBlocks.CQRS;
using catalogApi.Data;
using catalogApi.Models;


namespace catalogApi.Products.CreateProduct;

public class CreateProductHandler : ICommandHandler<CreateProductCommand, CreateProductResponse>
{

    public async Task<CreateProductResponse> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = command.Name,
            Categories = command.Categories,
            Description = command.Description,
            ImageFile = command.ImageFile,
            Price = command.Price
        };

        CatalogInitialData.Products.Add(product);

        return new CreateProductResponse(product.Id);
    }
}


public record CreateProductCommand(
    string Name,
    List<string> Categories,
    string Description,
    string ImageFile,
    decimal Price
): ICommand<CreateProductResponse>;

public record CreateProductResponse(Guid Id);