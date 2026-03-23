
namespace catalogApi.Products.CreateProduct;
public static class CreateProductEndpoint
{
    public static void MapCreateProduct(this IEndpointRouteBuilder app)
    {
        app.MapPost("/products", async (CreateProductCommand request) =>
        {
            var handler = new CreateProductHandler();
            var response = await handler.Handle(request);
            return Results.Created($"/products/{response.Id}", response);
        })
        .WithName("CreateProduct")
        .Produces<CreateProductResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Create Product")
        .WithDescription("Create a new product in the catalog");
    }
}
