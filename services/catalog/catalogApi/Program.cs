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

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Map endpoints
app.MapCreateProduct();
app.MapGetProducts();
app.MapGetProductById();
app.MapGetProductsByCategory();
app.MapUpdateProduct();
app.MapDeleteProduct();

app.Run();
