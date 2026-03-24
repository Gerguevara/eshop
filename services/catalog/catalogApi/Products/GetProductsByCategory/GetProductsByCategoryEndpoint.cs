namespace catalogApi.Products.GetProductsByCategory;

public class GetProductsByCategoryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/products/category/{category}", async (
            string category,
            [AsParameters] GetProductsByCategoryRequest request,
            ISender sender) =>
        {
            var query = new GetProductsByCategoryQuery(
                Category: category,
                Page: request.Page ?? 1,
                PageSize: request.PageSize ?? 10,
                SortBy: request.SortBy,
                IsDescending: request.IsDescending ?? false
            );

            var result = await sender.Send(query);
            return Results.Ok(result);
        })
        .WithName("GetProductsByCategory")
        .Produces<GetProductsByCategoryResponse>(StatusCodes.Status200OK)
        .WithSummary("Get Products By Category")
        .WithDescription("Get paginated and sorted products that belong to a specific category");
    }
}

public record GetProductsByCategoryRequest(
    int? Page,
    int? PageSize,
    string? SortBy,
    bool? IsDescending
);
