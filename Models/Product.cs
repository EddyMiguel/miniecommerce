using System.ComponentModel.DataAnnotations;

namespace  MiniEcommerce.Models
{
   public class Product
   {
      public int Id { get; set; }
      [Required]
      public string Name { get; set; }
      public string Description { get; set; }
      [Required]
      [Range(0.01, double.MaxValue)]
      public decimal Price { get; set; }
      [Required]
      [Range(0, int.MaxValue)]
      public int Stock { get; set; }
      
      public string ImageUrl { get; set; }
      public DateTime CreatedAt { get; set; } = DateTime.Now;
      public bool IsActive { get; set; }      
   }
}