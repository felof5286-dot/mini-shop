using MiniShop.Models;

namespace MiniShop.Data;

public static class ProductData
{
    public static List<Product> Products = new()
    {
        new Product { Id = 1, Name = "Wireless Mouse", Category = "Electronics", Price = 450, Description = "A comfortable wireless mouse for daily work and study." },
        new Product { Id = 2, Name = "Mechanical Keyboard", Category = "Electronics", Price = 1800, Description = "A mechanical keyboard with fast keys for typing and gaming." },
        new Product { Id = 3, Name = "Notebook", Category = "Stationery", Price = 80, Description = "A simple notebook with 100 pages for notes and lectures." },
        new Product { Id = 4, Name = "Blue Pen", Category = "Stationery", Price = 25, Description = "A blue pen that writes smoothly and lasts for a long time." },
        new Product { Id = 5, Name = "Backpack", Category = "Bags", Price = 950, Description = "A strong backpack with enough space for a laptop and books." },
        new Product { Id = 6, Name = "Water Bottle", Category = "Accessories", Price = 220, Description = "A reusable water bottle that keeps drinks cold for hours." }
    };
}
