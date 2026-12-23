using Microsoft.AspNetCore.Mvc;
using MyWebApp.Data;
using MyWebApp.Dto;
using MyWebApp.Models;

namespace MyWebApp.Controllers
{
    public class DashboardController(AppDbContext context) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Product()
        {
            var list = context.Products.Select(x => new ProductDto
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                ProductPrice = x.ProductPrice,
                ProductVariation = x.ProductVariation
            }).ToList();

            return View(new ProductPageViewModel { Products = list });
        }

        // Add aur Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveProduct([FromBody] Product product)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (product.ProductId == 0) context.Products.Add(product);
            else context.Products.Update(product);

            context.SaveChanges();
            return Ok();
        }

        // Edit ke liye data
        [HttpGet]
        public IActionResult GetProduct(int id)
        {
            var product = context.Products.Find(id);
            return product == null ? NotFound() : Json(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteProduct(int id)
        {
            var product = context.Products.Find(id);
            if (product == null) return NotFound();

            context.Products.Remove(product);
            context.SaveChanges();
            return Ok();
        }
    }
}