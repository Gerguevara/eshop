namespace catalogApi.Products.UpdateProduct;

public record UpdateProductRequest(
    Guid Id,
    string Name,
    List<string> Categories,
    string Description,
    string ImageFile,
    decimal Price
);

public static class UpdateProductEndpoint
{
    public static void MapUpdateProduct(this IEndpointRouteBuilder app)
    {
        app.MapPut("/products", async (UpdateProductRequest request) =>
        {
            var handler = new UpdateProductHandler();
            var command = new UpdateProductCommand(
                request.Id,
                request.Name,
                request.Categories,
                request.Description,
                request.ImageFile,
                request.Price
            );
            var response = await handler.Handle(command, CancellationToken.None);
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
