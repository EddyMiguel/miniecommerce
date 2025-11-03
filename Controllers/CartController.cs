using System.Security.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using MiniEcommerce.Data;
using MiniEcommerce.Models;

namespace MiniEcommerce.Controllers
{
   public class CartController : Controller
   {
      private readonly ApplicationDbContext _context;

      public CartController(ApplicationDbContext context)
      {
         _context = context;
      }

      public async Task<IActionResult> Index()
      {
         var userId = HttpContext.Session.GetInt32("UserId");
         if (userId == null)
            return RedirectToAction("Login", "Auth");

         var cartItems = await _context.CartItems
            .Include(ci => ci.Product)
            .Where(Ci => Ci.UserId == userId)
            .ToListAsync();

         var total = cartItems.Sum(ci => ci.Product.Price * ci.Quantity);
         ViewBag.Total = total;

         return View(cartItems);
      }

      [HttpPost("cart/add/{productId}")]
      public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
      {
         var userId = HttpContext.Session.GetInt32("UserId");
         if (userId == null)
            return Json(new { success = false, message = "Debe iniciar sesion" });

         var product = await _context.Products.FindAsync(productId);
         if (product == null || !product.IsActive)
            return Json(new { success = false, message = "Producto no encontrado" });

         if (product.Stock < quantity)
            return Json(new { success = false, message = "Stock insuficiente" });

         var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(ci => ci.UserId == userId && ci.ProductId == productId);

         if (existingItem != null)
         {
            existingItem.Quantity += quantity;
         }
         else
         {
            var cartItem = new CartItem
            {
               UserId = userId.Value,
               ProductId = productId,
               Quantity = quantity
            };

            _context.CartItems.Add(cartItem);
         }

         await _context.SaveChangesAsync();

         var cartCount = await _context.CartItems
            .Where(ci => ci.UserId == userId)
            .SumAsync(ci => ci.Quantity);

         return Json(new
         {
            success = true,
            message = "Producto agregado al carrito",
            cartCount = cartCount
         });
      }

      [HttpPost("cart/update/{id}")]
      public async Task<IActionResult> UpdateQuantity(int id, int quantity)
      {
         var userId = HttpContext.Session.GetInt32("UserId");
         var cartItem = await _context.CartItems
            .Include(ci => ci.Product)
            .FirstOrDefaultAsync(ci => ci.Id == id && ci.UserId == userId);

         if (cartItem == null)
            return Json(new { success = false, message = "Item no encontrado" });

         if (quantity <= 0)
         {
            _context.CartItems.Remove(cartItem);
         }
         else
         {
            if (cartItem.Product.Stock < quantity)
               return Json(new { success = false, message = "Stock insuficiente" });

            cartItem.Quantity = quantity;
         }

         await _context.SaveChangesAsync();

         var cartItems = await _context.CartItems
            .Include(_ci => _ci.Product)
            .Where(ci => ci.UserId == userId)
            .ToListAsync();

         var itemTotal = cartItem.Quantity * cartItem.Product.Price;
         var grandTotal = cartItems.Sum(ci => ci.Product.Price * ci.Quantity);
         var cartCount = cartItems.Sum(ci => ci.Quantity);

         return Json(new
         {
            success = true,
            itemTotal = itemTotal.ToString("C"),
            grandTotal = grandTotal.ToString("C"),
            cartCount = cartCount
         });
      }

      [HttpPost("cart/remove/{id}")]
      public async Task<IActionResult> RemoveFromCart(int id)
      {
         var userId = HttpContext.Session.GetInt32("UserId");
         var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(ci => ci.Id == id && ci.UserId == userId);

         if (cartItem != null)
         {
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

         }

         return RedirectToAction("Index");

      }  
      
      [HttpGet("cart/count")]
      public async Task<IActionResult> GetCartCount()
      {
         var userId = HttpContext.Session.GetInt32("UserId");
         if (userId == null)
            return Json(new { count = 0 });

         var count = await _context.CartItems
            .Where(ci => ci.UserId == userId)
            .SumAsync(ci => ci.Quantity);

         return Json(new { count = count });    
      }
   }
}