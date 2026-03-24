using BuildingBlocks.CQRS;
using catalogApi.Exceptions;
using catalogApi.Models;


namespace catalogApi.Products.GetProductById;

public class GetProductByIdHandler(IDocumentSession session) : IQueryHandler<GetProductByIdQuery, GetProductByIdResponse>
{
    public async Task<GetProductByIdResponse> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        var product = await session.LoadAsync<Product>(query.Id, cancellationToken);
        
        if (product is null)
        {
            throw new ProductNotFoundException(query.Id);
        }

        return new GetProductByIdResponse(product);
    }
}

public record GetProductByIdQuery(Guid Id) : IQuery<GetProductByIdResponse>;

public record GetProductByIdResponse(Product Product);
