namespace catalogApi.Products.GetProducts;

public static class GetProductsEndpoint
{
    public static void MapGetProducts(this IEndpointRouteBuilder app)
    {
        app.MapGet("/products", async () =>
        {
            var handler = new GetProductsHandler();
            var query = new GetProductsQuery();
            var response = await handler.Handle(query, CancellationToken.None);
            return Results.Ok(response);
        })
        .WithName("GetProducts")
        .Produces<GetProductsResponse>(StatusCodes.Status200OK)
        .WithSummary("Get Products")
        .WithDescription("Get all products from the catalog");
    }
}
