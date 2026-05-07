using Microsoft.AspNetCore.Mvc;
using mvctask1.Models;
using mvctask1.ViewModels;
using PustokClassTask.DAL;
using Unipluss.Sign.ExternalContract.Entities;

namespace mvctask1.Controllers
{
    public class HomeController : Controller
    {
        public readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {

            //List<Product> products = new List<Product> {
            //    new Product { Brand = "Apple", Name = "iPhone 14 Pro Max", Price = 1099.99m, ImagePath = "product-1.jpg" },
            //    new Product { Brand = "Samsung", Name = "Galaxy S23 Ultra", Price = 1199.99m, ImagePath = "product-2.jpg" },
            //    new Product { Brand = "Google", Name = "Pixel 7 Pro", Price = 899.99m, ImagePath = "product-3.jpg" },
            //    new Product { Brand = "OnePlus", Name = "OnePlus 11 Pro", Price = 699.99m, ImagePath = "product-4.jpg" }
            //};

            //_context.AddRange(products);
            //_context.SaveChanges();

            HomeVM vm = new HomeVM { Products = _context.Products.ToList() };

            return View(vm);
        }
    }
}
