using BuildingBlocks.CQRS;
using catalogApi.Data;
using catalogApi.Exceptions;

namespace catalogApi.Products.DeleteProduct;

public class DeleteProductHandler : ICommandHandler<DeleteProductCommand, DeleteProductResponse>
{
    public async Task<DeleteProductResponse> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        var product = CatalogInitialData.Products.FirstOrDefault(p => p.Id == command.Id);
        
        if (product is null)
        {
            throw new ProductNotFoundException(command.Id);
        }

        CatalogInitialData.Products.Remove(product);

        return new DeleteProductResponse(true);
    }
}

public record DeleteProductCommand(Guid Id) : ICommand<DeleteProductResponse>;

public record DeleteProductResponse(bool IsSuccess);
