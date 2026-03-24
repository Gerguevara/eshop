using BuildingBlocks.CQRS;
using catalogApi.Data;
using catalogApi.Exceptions;
using catalogApi.Models;

namespace catalogApi.Products.GetProductById;

public class GetProductByIdHandler : IQueryHandler<GetProductByIdQuery, GetProductByIdResponse>
{
    public async Task<GetProductByIdResponse> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        var product = CatalogInitialData.Products.FirstOrDefault(p => p.Id == query.Id);
        
        if (product is null)
        {
            throw new ProductNotFoundException(query.Id);
        }

        return new GetProductByIdResponse(product);
    }
}

public record GetProductByIdQuery(Guid Id) : IQuery<GetProductByIdResponse>;

public record GetProductByIdResponse(Product Product);
