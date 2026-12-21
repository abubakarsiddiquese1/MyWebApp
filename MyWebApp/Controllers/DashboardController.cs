using Microsoft.AspNetCore.Mvc;
using MyWebApp.Data;
using MyWebApp.Dto;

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
            return View(list);
        }
    }
}