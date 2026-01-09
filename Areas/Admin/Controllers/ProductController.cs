using front_to_back_code.Areas.Admin.ViewModels.Product;
using front_to_back_code.DAL;
using front_to_back_code.Models;
using front_to_back_code.Utilities.Exsetions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace front_to_back_code.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {

            List<GetProductVM> productVMs = await _context.Products
                .Include(p=>p.Category)
                .Select(p=>new GetProductVM
                {
                    Id=p.Id,
                    Title=p.Title,
                    Price=p.Price,
                    Discount=p.Discount,
                    Category = p.Category,
                    Image = p.Image
                })
                .ToListAsync();
                
                
            return View(productVMs);
        }
        [HttpGet]
       

      
        public async Task<IActionResult> Create()
        {
            CreateProductVM createProductVM = new CreateProductVM()
            {
                Categories = await _context.Categories.ToListAsync()
            };
            return View(createProductVM);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductVM createProductVM)
        {
            createProductVM.Categories=await _context.Categories.ToListAsync();
            if(!ModelState.IsValid)
            {
                return View(createProductVM);
            }
            bool result = await _context.Categories.AnyAsync(c => c.Id == createProductVM.CategoryId);
            if(!result)
            {
                ModelState.AddModelError(nameof(createProductVM.CategoryId), "category not found");
                return View(createProductVM);
            }

            Product product = new Product()
            {
                Title = createProductVM.Title,
                Discount = createProductVM.Discount,
                Price = createProductVM.Price,
                CategoryId = createProductVM.CategoryId,
               Image = await createProductVM.Photo.CreateFileAsync(_env.WebRootPath,"Admin", "img")
            };




            await _context.Products.AddAsync(product);
           await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }



        public async Task<IActionResult> Update(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }

            Product product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);


            if (product == null)
            {
                return NotFound();
            }
            //return View(product);

            UpdateProductVM UpdateProductVM = new UpdateProductVM()
            {
                Title = product.Title,
                Discount = product.Discount,
                Price = product.Price,
                CategoryId = product.CategoryId,
                Categories=await _context.Categories.ToListAsync(),
            };
            return View(UpdateProductVM);

        }

        

    
        public async Task<IActionResult> Update(int? id, UpdateProductVM UpdateProductVM)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }

            Product exists = await _context.Products.FirstOrDefaultAsync(c => c.Id == id);


            if (exists == null)
            {
                return NotFound();
            }
            UpdateProductVM.Categories=await _context.Categories.ToListAsync();

            if (!ModelState.IsValid)
            {
                return View();
            }

            bool result = await _context.Products.AnyAsync(c => c.Id == UpdateProductVM.CategoryId);
            if (result)
            {
                ModelState.AddModelError("Name", "Bu product var artiq");
                return View(result);
            }

            exists.Title = UpdateProductVM.Title;
            exists.Discount = UpdateProductVM.Discount;
            exists.Price = UpdateProductVM.Price;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }

            Product product = await _context.Products.FirstOrDefaultAsync(c => c.Id == id);


            if (product == null)
            {
                return NotFound();
            }

            if (!product.IsDeleted)
            {
                product.IsDeleted = true;
            }
            else
            {
                _context.Products.Remove(product);
            }


            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Product product = await _context.Products.FirstOrDefaultAsync(c => c.Id == id);

            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}



