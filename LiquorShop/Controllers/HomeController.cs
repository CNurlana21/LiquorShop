using LiquorShop.Models;
using Microsoft.AspNetCore.Mvc;

namespace LiquorShop.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            //        List<Slider> sliders = new List<Slider>
            //{
            //    new Slider { Id = 1, Image = "slider1.jpg", Title = "Welcome" },
            //    new Slider { Id = 2, Image = "slider2.jpg", Title = "Sale" }
            //};

            //        return View(sliders);
            //        var products = new List<Product>
            //{
            //    new Product { Id = 1, Name = "Shoes", Price = 50, Image = "shoe.jpg" },
            //    new Product { Id = 2, Name = "Bag", Price = 80, Image = "bag.jpg" }
            //};

            //        return View(products);
            var sliders = new List<Slider>()
    {
        new Slider { Title = "Welcome", Subtitle = "Best drinks", ImageUrl = "slide-1.jpg" },
        new Slider { Title = "New Collection", Subtitle = "Try now", ImageUrl = "slide-2.jpg" }
    };

            var products = new List<Product>()
    {
        new Product { Name = "Whisky", Price = 25, ImageUrl = "prod-1.jpg" },
        new Product { Name = "Vodka", Price = 30, ImageUrl = "prod-2.jpg" }
    };

            var vm = new HomeVM
            {
                Sliders = sliders,
                Products = products
            };

            return View(vm);
        }
    }
}
