using catalogApi.Products.CreateProduct;
using catalogApi.Products.DeleteProduct;
using catalogApi.Products.GetProductById;
using catalogApi.Products.GetProducts;
using catalogApi.Products.GetProductsByCategory;
using catalogApi.Products.UpdateProduct;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register Carter modules
builder.Services.AddCarter();

// Register MediatR handlers
builder.Services.AddMediatR(config =>
{
    // using reflection to register all handlers in the assembly containing Program
    // config.RegisterServicesFromAssembly(typeof(Program).Assembly);
    // Alternatively, register handlers from specific assemblies
    config.RegisterServicesFromAssemblyContaining<CreateProductHandler>();
    config.RegisterServicesFromAssemblyContaining<DeleteProductHandler>();
    config.RegisterServicesFromAssemblyContaining<GetProductByIdHandler>();
    config.RegisterServicesFromAssemblyContaining<GetProductsHandler>();
    config.RegisterServicesFromAssemblyContaining<GetProductsByCategoryHandler>();
    config.RegisterServicesFromAssemblyContaining<UpdateProductHandler>();
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Map endpoints with Carter
app.MapCarter();

// Default endpoints
app.MapGetProducts();
app.MapGetProductById();
app.MapGetProductsByCategory();
app.MapUpdateProduct();
app.MapDeleteProduct();

app.Run();
