using LiquorShop.Models;
using LiquorShop.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LiquorShop.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var vm = new HomeVM
            {
                Sliders = new List<Slider>
                {
                    new Slider { Id = 1, Title = "Slider 1", ImageUrl = "/images/slider1.jpg" },
                    new Slider { Id = 2, Title = "Slider 2", ImageUrl = "/images/slider2.jpg" },
                    new Slider { Id = 3, Title = "Slider 3", ImageUrl = "/images/slider3.jpg" }
                },
                Products = new List<Product>
                {
                    new Product { Id = 1, Name = "Product 1", Price = 19.99m, Image = "/images/product1.jpg" },
                    new Product { Id = 2, Name = "Product 2", Price = 29.99m, Image = "/images/product2.jpg" },
                    new Product { Id = 3, Name = "Product 3", Price = 39.99m, Image = "/images/product3.jpg" }
                }
            };

            return View(vm);
        }

    }
}