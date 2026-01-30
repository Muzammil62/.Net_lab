using Microsoft.AspNetCore.Mvc;
using Razor.Models;

namespace Razor.Controllers
{
    public class ProductController1 : Controller
    {
        public IActionResult Index()
        {
            List<Product> products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Price = 55000, Quantity = 4},
                new Product { Id = 2, Name = "Mobile", Price = 25000, Quantity = 5 },
                new Product { Id = 3, Name = "Headphones", Price = 30000, Quantity = 6 }
                };
            return View(products);
        }
    }
}
