namespace catalogApi.Products.GetProductsByCategory;

public static class GetProductsByCategoryEndpoint
{
    public static void MapGetProductsByCategory(this IEndpointRouteBuilder app)
    {
        app.MapGet("/products/category/{category}", async (string category) =>
        {
            var handler = new GetProductsByCategoryHandler();
            var query = new GetProductsByCategoryQuery(category);
            var response = await handler.Handle(query, CancellationToken.None);
            return Results.Ok(response);
        })
        .WithName("GetProductsByCategory")
        .Produces<GetProductsByCategoryResponse>(StatusCodes.Status200OK)
        .WithSummary("Get Products By Category")
        .WithDescription("Get all products that belong to a specific category");
    }
}
