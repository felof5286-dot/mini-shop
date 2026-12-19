using Microsoft.AspNetCore.Mvc;
using MiniShop.Data;

namespace MiniShop.Controllers;

public class ProductsController : Controller
{
    public IActionResult Index(string? search, string? category)
    {
        var products = ProductData.Products;

        if (!string.IsNullOrWhiteSpace(search))
        {
            products = products
                .Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            products = products
                .Where(p => p.Category == category)
                .ToList();
        }

        ViewBag.Search = search;
        ViewBag.Category = category;
        ViewBag.Categories = ProductData.Products
            .Select(p => p.Category)
            .Distinct()
            .ToList();

        return View(products);
    }

    public IActionResult Details(int id)
    {
        var product = ProductData.Products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }
}
