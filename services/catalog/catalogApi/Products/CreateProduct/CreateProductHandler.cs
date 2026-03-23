using catalogApi.Data;
using catalogApi.Models;
using MediatR;

namespace catalogApi.Products.CreateProduct;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, CreateProductResponse>
{
    public Task<CreateProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Categories = request.Categories,
            Description = request.Description,
            ImageFile = request.ImageFile,
            Price = request.Price
        };

        CatalogInitialData.Products.Add(product);

        return Task.FromResult(new CreateProductResponse(product.Id));
    }
}


public record CreateProductCommand(
    string Name,
    List<string> Categories,
    string Description,
    string ImageFile,
    decimal Price
): IRequest<CreateProductResponse>;

public record CreateProductResponse(Guid Id);