using Microsoft.EntityFrameworkCore;
using MiniEcommerce.Models;

namespace MiniEcommerce.Data
{
   public class ApplicationDbContext : DbContext
   {
      public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

      public DbSet<User> Users { get; set; }
      public DbSet<Product> Products { get; set; }
      public DbSet<CartItem> CartItems { get; set; }
      
      protected override void OnModelCreating(ModelBuilder modelBuilder)
      {
         modelBuilder.Entity<User>()
         .HasIndex(u => u.Email)
         .IsUnique();

         modelBuilder.Entity<Product>()
         .Property(p => p.Price)
         .HasColumnType("decimal(18,2)");

         base.OnModelCreating(modelBuilder);
      }
   }
}