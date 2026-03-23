using catalogApi.Models;

namespace catalogApi.Data;

public static class CatalogInitialData
{
    public static List<Product> Products { get; } = new()
    {
        new Product
        {
            Id = Guid.NewGuid(),
            Name = "IPhone X",
            Categories = new List<string> { "Smart Phone" },
            Description = "This phone is the company's biggest change to its flagship smartphone in years.",
            ImageFile = "product-1.png",
            Price = 950.00M
        },
        new Product
        {
            Id = Guid.NewGuid(),
            Name = "Samsung 10",
            Categories = new List<string> { "Smart Phone" },
            Description = "This phone is the company's biggest change to its flagship smartphone in years.",
            ImageFile = "product-2.png",
            Price = 840.00M
        },
        new Product
        {
            Id = Guid.NewGuid(),
            Name = "Huawei Plus",
            Categories = new List<string> { "White Appliances" },
            Description = "This phone is the company's biggest change to its flagship smartphone in years.",
            ImageFile = "product-3.png",
            Price = 650.00M
        },
        new Product
        {
            Id = Guid.NewGuid(),
            Name = "Xiaomi Mi 9",
            Categories = new List<string> { "White Appliances" },
            Description = "This phone is the company's biggest change to its flagship smartphone in years.",
            ImageFile = "product-4.png",
            Price = 470.00M
        },
        new Product
        {
            Id = Guid.NewGuid(),
            Name = "HTC U11+ Plus",
            Categories = new List<string> { "Smart Phone" },
            Description = "This phone is the company's biggest change to its flagship smartphone in years.",
            ImageFile = "product-5.png",
            Price = 380.00M
        },
        new Product
        {
            Id = Guid.NewGuid(),
            Name = "LG G7 ThinQ",
            Categories = new List<string> { "Home Kitchen" },
            Description = "This phone is the company's biggest change to its flagship smartphone in years.",
            ImageFile = "product-6.png",
            Price = 240.00M
        }
    };
}
