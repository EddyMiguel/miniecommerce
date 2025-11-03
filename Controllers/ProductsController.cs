using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniEcommerce.Data;
using MiniEcommerce.Models;

namespace MiniEcommerce.Controllers
{
   public class ProductsController : Controller
   {
      private readonly ApplicationDbContext _context;

      public ProductsController(ApplicationDbContext context)
      {
         _context = context;
      }

      public async Task<IActionResult> Index()
      {
         var products = await _context.Products
         .Where(p => p.IsActive)
         .OrderByDescending(p => p.CreatedAt)
         .ToListAsync();

         return View(products);
      }

      [HttpGet("products/{id}")]
      public async Task<IActionResult> Details(int id)
      {
         var product = await _context.Products
         .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

         if (product == null)
            return NotFound();

         return View(product);
      }
   }
}