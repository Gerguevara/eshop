namespace catalogApi.Products.GetProducts;

public class GetProductsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/products", async (
            [AsParameters] GetProductsRequest request,
            ISender sender) =>
        {
            var query = new GetProductsQuery(
                Page: request.Page ?? 1,
                PageSize: request.PageSize ?? 10,
                SortBy: request.SortBy,
                IsDescending: request.IsDescending ?? false
            );

            var result = await sender.Send(query);
            return Results.Ok(result);
        })
        .WithName("GetProducts")
        .Produces<GetProductsResponse>(StatusCodes.Status200OK)
        .WithSummary("Get Products")
        .WithDescription("Get paginated and sorted products from the catalog");
    }
}

public record GetProductsRequest(
    int? Page,
    int? PageSize,
    string? SortBy,
    bool? IsDescending
);
