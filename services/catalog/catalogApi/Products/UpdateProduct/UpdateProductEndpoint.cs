using catalogApi.Models;

namespace catalogApi.Products.UpdateProduct;

public record UpdateProductRequest(
    Guid Id,
    string Name,
    string Category,
    string Description,
    string ImageFile,
    decimal Price
);

public record UpdateProductResponse(bool IsSuccess);

public static class UpdateProductEndpoint
{
    public static void MapUpdateProduct(this IEndpointRouteBuilder app)
    {
        app.MapPut("/products", async (UpdateProductRequest request) =>
        {
            var handler = new UpdateProductHandler();
            var response = await handler.Handle(request);
            return Results.Ok(response);
        })
        .WithName("UpdateProduct")
        .Produces<UpdateProductResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Update Product")
        .WithDescription("Update an existing product in the catalog");
    }
}
