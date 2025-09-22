using Microsoft.AspNetCore.Mvc;
using MVC_Lesson.Models;


namespace MVC_Lesson.Controllers
{
    public class ProductsController : Controller
    {
        public static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 999.99M },
            new Product { Id = 2, Name = "Smartphone", Price = 499.99M },
            new Product { Id = 3, Name = "Tablet", Price = 299.99M }
        };

        public IActionResult Index()
        {
            return View(products);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                product.Id = products.Max(p => p.Id) + 1;
                products.Add(product);
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }
        public IActionResult Show(int id)
        {
            Product? product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}
