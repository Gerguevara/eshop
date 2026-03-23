using catalogApi.Models;

namespace catalogApi.Products.GetProductById;

public record GetProductByIdResponse(Product Product);

public static class GetProductByIdEndpoint
{
    public static void MapGetProductById(this IEndpointRouteBuilder app)
    {
        app.MapGet("/products/{id}", async (Guid id) =>
        {
            var handler = new GetProductByIdHandler();
            var response = await handler.Handle(id);
            return Results.Ok(response);
        })
        .WithName("GetProductById")
        .Produces<GetProductByIdResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithSummary("Get Product By Id")
        .WithDescription("Get a product by its unique identifier");
    }
}
