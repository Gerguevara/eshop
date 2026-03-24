namespace catalogApi.Products.DeleteProduct;

public static class DeleteProductEndpoint
{
    public static void MapDeleteProduct(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/products/{id}", async (Guid id) =>
        {
            var handler = new DeleteProductHandler();
            var command = new DeleteProductCommand(id);
            var response = await handler.Handle(command, CancellationToken.None);
            return Results.Ok(response);
        })
        .WithName("DeleteProduct")
        .Produces<DeleteProductResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithSummary("Delete Product")
        .WithDescription("Delete a product from the catalog");
    }
}
