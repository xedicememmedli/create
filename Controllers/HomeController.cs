using front_to_back_code.DAL;
using front_to_back_code.Models;
using front_to_back_code.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace front_to_back_code.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Product> Products = new List<Product>()
{
    new Product
    {
        Id=1,
        Title="Title 1",
        Discount=20,
        Price = 49.90,
        Image="1-1-524x617.png"
    },
    new Product
    {
        Id=2,
        Title="Title 2",
        Discount=20,
        Price = 49.90,
        Image="1-1-524x617.png"
    },
     new Product
     {
        Id=3,
        Title="Title 3",
        Discount=20,
        Price = 49.90,
        Image="1-1-524x617.png"

      },
     new Product
     {
         Id =4,
         Title = "Title 3",
         Discount = 20,
         Price = 49.90,
         Image = "1-1-524x617.png"
      },
     new Product
     {
        Id=5,
        Title="Title 3",
        Discount=20,
        Price = 49.90,
        Image="1-1-524x617.png"
     },
     new Product
     {
        Id=6,
        Title="Title 3",
        Discount=20,
        Price = 49.90,
        Image="1-1-524x617.png"
     },
     new Product
     {
        Id=7,
        Title="Title 3",
        Discount=20,
        Price = 49.90,
        Image="1-1-524x617.png"
     },
     new Product
     {
        Id=8,
        Title="Title 3",
        Discount=20,
        Price = 49.90,
        Image="1-1-524x617.png"
     },
     new Product
     {
        Id=9,
        Title="Title 3",
        Discount=20,
        Price = 49.90,
        Image="1-1-524x617.png"
     },
     new Product
     {
        Id=10,
        Title="Title 3",
        Discount=20,
        Price = 49.90,
        Image="1-1-524x617.png"
     }
            };

            List<Category> categories = new List<Category>
{
    new Category
    {
        Id = 1,
        Title = "1",
        //Description = "Fast and easy to use."
    },
    new Category
    {
        Id = 2,
        Title = "2",
        //Description = "Improves performance."
    },
    new Category
    {
        Id = 3,
        Title = "3",
        //Description = "Secure and reliable."
    },
    new Category
    {
        Id = 4,
        Title = "4",
        //Description = "Flexible and scalable."
    }
};


            HomeVM homeVM = new HomeVM
            {

                Categories = _context.Categories.ToList(),
                Products = _context.Products.ToList()
            };
            return View(homeVM);
        }
    }
}
