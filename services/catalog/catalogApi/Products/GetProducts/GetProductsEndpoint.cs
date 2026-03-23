using catalogApi.Models;

namespace catalogApi.Products.GetProducts;

public record GetProductsResponse(IEnumerable<Product> Products);

public static class GetProductsEndpoint
{
    public static void MapGetProducts(this IEndpointRouteBuilder app)
    {
        app.MapGet("/products", async () =>
        {
            var handler = new GetProductsHandler();
            var response = await handler.Handle();
            return Results.Ok(response);
        })
        .WithName("GetProducts")
        .Produces<GetProductsResponse>(StatusCodes.Status200OK)
        .WithSummary("Get Products")
        .WithDescription("Get all products from the catalog");
    }
}
