using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniEcommerce.Data;
using MiniEcommerce.Models;

namespace MiniEcommerce.Controllers
{
   [Route("admin")]
   public class AdminController : Controller
   {
      private readonly ApplicationDbContext _context;

      public AdminController(ApplicationDbContext context)
      {
         _context = context;
      }

      private bool IsAdmin()
      {
         return HttpContext.Session.GetString("UserRole") == "Admin";
      }

      [HttpGet("")]
      public IActionResult Dashboard()
      {
         if (!IsAdmin()) return RedirectToAction("Login", "Auth");
         return View();
      }

      [HttpGet("products")]
      public async Task<IActionResult> Products()
      {
         if (!IsAdmin()) return RedirectToAction("Login", "Auth");

         var products = await _context.Products
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
         return View(products);
      }

      [HttpGet("products/create")]
      public IActionResult CretaeProduct()
      {
         if (!IsAdmin()) return RedirectToAction("Login", "Auth");
         return View();
      }

      [HttpPost("products/create")]
      public async Task<IActionResult> CreateProduct(Product product)
      {
         if (!IsAdmin()) return RedirectToAction("Login", "login");

         if (ModelState.IsValid)
         {
            product.CreatedAt = DateTime.Now;
            product.IsActive = true;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            TempData["SuccesMessage"] = "Producto creado exitosamente";
            return RedirectToAction("Products");
         }

         return View(product);
      }

      [HttpGet("products/edit/{id}")]
      public async Task<IActionResult> EditProduct(int id)
      {
         if (!IsAdmin()) return RedirectToAction("Login", "Auth");

         var product = await _context.Products.FindAsync(id);
         if (product == null) return NotFound();

         return View(product);
      }

      [HttpPost("products/edit/{id}")]
      public async Task<IActionResult> EditProduct(int id, Product updateProduct)
      {
         if (!IsAdmin()) return RedirectToAction("Login", "Auth");

         if (ModelState.IsValid)
         {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            product.Name = updateProduct.Name;
            product.Description = updateProduct.Description;
            product.Price = updateProduct.Price;
            product.Stock = updateProduct.Stock;
            product.ImageUrl = updateProduct.ImageUrl;
            product.IsActive = updateProduct.IsActive;

            await _context.SaveChangesAsync();

            TempData["SuccesMessage"] = "Producto actualizado exitosamente";
            return RedirectToAction("Products");
         }

         return View(updateProduct);
      }

      [HttpPost("products/delete/{id}")]
      public async Task<IActionResult> DeleteProduct(int id)
      {
         if (!IsAdmin()) return RedirectToAction("Login", "Auth");

         var product = await _context.Products.FindAsync(id);
         if (product != null)
         {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Producto eliminado exitosamente";
         }

         return RedirectToAction("Products");
      }

      [HttpGet("users")]
      public async Task<IActionResult> Users()
      {
         if (IsAdmin()) return RedirectToAction("Login", "Auth");

         var users = await _context.Users
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();
         return View(users);
      }

      [HttpPost("users/make-admin/{id}")]
      public async Task<IActionResult> MakeAdmin(int id)
      {
         if (!IsAdmin()) return RedirectToAction("Login", "Auth");

         var user = await _context.Users.FindAsync(id);
         if (user != null)
         {
            user.Role = "Admin";
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Usuario promovido a administrador";
         }

         return RedirectToAction("Users");
      }
   }
}