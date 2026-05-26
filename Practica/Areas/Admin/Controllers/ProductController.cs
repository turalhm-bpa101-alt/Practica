using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica.DAL;
using Practica.Models;
using Practica.Utilities.ImageFile;

namespace Practica.Areas.Admin.Controllers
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
            List<Product> products = await _context.Products.Include(x => x.Category).ToListAsync();
            return View(products);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _context.Categories.Where(x => !x.IsDeleted).ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {

            Product newproduct = new Product
            {
                Name= product.Name,
                Description=product.Description,
                Price=product.Price,
                CategoryId=product.CategoryId,
                GameId=product.GameId,
            };
              newproduct.ImageUrl = product.ImageFile.SaveImage(_env, "uploads/products");
            await _context.Products.AddAsync(newproduct);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> SoftDelete(int id)
        {
            Product? product = await _context.Products
                .FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
            {
                return NotFound();
            }
            product.IsDeleted = true;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            Product? product = await _context.Products
                .FirstOrDefaultAsync(x => x.Id == id);

            ViewBag.Categories = await _context.Categories
                .Where(x => !x.IsDeleted)
                .ToListAsync();

            return View(product);
        }
        [HttpPost]
        public async Task<IActionResult> Update(Product product)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _context.Categories
                    .Where(x => !x.IsDeleted)
                    .ToListAsync();

                return View();
            }

            _context.Products.Update(product);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
