using catalogApi.Products.CreateProduct;
using catalogApi.Products.DeleteProduct;
using catalogApi.Products.GetProductById;
using catalogApi.Products.GetProducts;
using catalogApi.Products.GetProductsByCategory;
using catalogApi.Products.UpdateProduct;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddOpenApi();

// Register Carter modules explicitly to ensure discovery
builder.Services.AddCarter(configurator: c =>
{
    c.WithModule<CreateProductEndpoint>();
    c.WithModule<DeleteProductEndpoint>();
    c.WithModule<GetProductByIdEndpoint>();
    c.WithModule<GetProductsEndpoint>();
    c.WithModule<GetProductsByCategoryEndpoint>();
    c.WithModule<UpdateProductEndpoint>();
});

// Register MediatR handlers — scan all handlers in this assembly
builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

// Register Marten document store
builder.Services.AddMarten(options =>
{
    options.Connection(builder.Configuration.GetConnectionString("MartenConnection") ?? throw new InvalidOperationException("MartenConnection configuration not found"));
}).UseLightweightSessions();


var app = builder.Build();

// Configure the HTTP request pipeline  for swagger in development environment
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/openapi/v1.json", "Catalog API V1"));
}

// Map all Carter endpoints (ICarterModule implementations)
app.MapCarter();

app.Run();
