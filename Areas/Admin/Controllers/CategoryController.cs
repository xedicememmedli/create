using front_to_back_code.DAL;
using front_to_back_code.Models;
using front_to_back_code.Utilities.Enums;
using front_to_back_code.Utilities.Exsetions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace front_to_back_code.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {

        private readonly AppDbContext _context;
        private object _env;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {

            List<Category> categories = await _context.Categories.ToListAsync();
            return View(categories);
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            bool result = await _context.Categories.AnyAsync(p => p.Title == category.Title);


            if (result)
            {
                ModelState.AddModelError("Title", "Bu title sistemde var");
                return View();
            }

            //if (!category.Photo.ValidateSize(FileSize.KB, 5))
            //{
            //    if (category.Photo.Length > 2 * 1024 * 1024)
            //    {
            //        ModelState.AddModelError("Photo", "Siz duzgun hecmde file elave etmirsiz.");
            //        return View();
            //    }


            //    //string path = "C:\\Users\\PC\\source\\repos\\front to back code\\wwwroot\\Admin\\img\\" + fileName;

            //    //string fileName = String.Concat(Guid.NewGuid().ToString(), category.Photo.FileName);
            //    //string path = Path.Combine(_env.WebrootPath + "admin", "img", fileName);
            //    //FileStream fileStream = new(path, FileMode.Create);
            //    //await category.Photo.CopyToAsync(fileStream);
            //    //fileStream.Close();
            //    //category.Image = fileName;

            //    //category.Image = await category.Photo.CreateFileAsync();


            //}

            await _context.AddAsync(category);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }

            Category category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);


            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }




        [HttpPost]
        public async Task<IActionResult> Update(int? id, Category category)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }

            Category exists = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);


            if (exists == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View();
            }

            bool result = await _context.Categories.AnyAsync(c => c.Title == category.Title);
            if (result)
            {
                ModelState.AddModelError("Name", "Bu category var artiq");
                return View();
            }

            exists.Title = category.Title;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }

            Category category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);


            if (category == null)
            {
                return NotFound();
            }

            if (!category.IsDeleted)
            {
                category.IsDeleted = true;
            }
            else
            {
                _context.Categories.Remove(category);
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
            Category category = await _context.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }
    }
}



