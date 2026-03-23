namespace catalogApi.Products.DeleteProduct;

public record DeleteProductResponse(bool IsSuccess);

public static class DeleteProductEndpoint
{
    public static void MapDeleteProduct(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/products/{id}", async (Guid id) =>
        {
            var handler = new DeleteProductHandler();
            var response = await handler.Handle(id);
            return Results.Ok(response);
        })
        .WithName("DeleteProduct")
        .Produces<DeleteProductResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithSummary("Delete Product")
        .WithDescription("Delete a product from the catalog");
    }
}
