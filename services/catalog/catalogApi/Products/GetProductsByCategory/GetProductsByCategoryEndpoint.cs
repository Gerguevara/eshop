using catalogApi.Models;

namespace catalogApi.Products.GetProductsByCategory;

public record GetProductsByCategoryResponse(IEnumerable<Product> Products);

public static class GetProductsByCategoryEndpoint
{
    public static void MapGetProductsByCategory(this IEndpointRouteBuilder app)
    {
        app.MapGet("/products/category/{category}", async (string category) =>
        {
            var handler = new GetProductsByCategoryHandler();
            var response = await handler.Handle(category);
            return Results.Ok(response);
        })
        .WithName("GetProductsByCategory")
        .Produces<GetProductsByCategoryResponse>(StatusCodes.Status200OK)
        .WithSummary("Get Products By Category")
        .WithDescription("Get all products that belong to a specific category");
    }
}
