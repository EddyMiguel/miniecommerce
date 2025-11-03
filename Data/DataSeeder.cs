using Microsoft.EntityFrameworkCore;
using MiniEcommerce.Models;

namespace MiniEcommerce.Data
{
    public static class DataSeeder
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Asegurar que la base de datos esté creada
            context.Database.EnsureCreated();

            // Verificar si ya existen usuarios
            if (context.Users.Any())
            {
                Console.WriteLine("La base de datos ya tiene datos, saltando seeder...");
                return;
            }

            Console.WriteLine("Iniciando DataSeeder...");

            // Crear usuario administrador con hash REAL
            var adminUser = new User
            {
                Username = "admin",
                Email = "admin@miniecommerce.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123", 11),
                Role = "Admin",
                CreatedAt = DateTime.Now
            };

            context.Users.Add(adminUser);
            context.SaveChanges();

            Console.WriteLine("✅ Usuario administrador creado:");
            Console.WriteLine($"   Email: admin@miniecommerce.com");
            Console.WriteLine($"   Password: admin123");
            Console.WriteLine($"   Hash: {adminUser.PasswordHash}");

            // Crear productos de ejemplo
            var products = new Product[]
            {
                new Product
                {
                    Name = "Laptop Gaming",
                    Description = "Laptop potente para gaming y trabajo",
                    Price = 1200.99m,
                    Stock = 10,
                    ImageUrl = "https://images.unsplash.com/photo-1603302576837-37561b2e2302?w=400",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new Product
                {
                    Name = "Smartphone Android",
                    Description = "Teléfono inteligente con cámara de alta resolución",
                    Price = 599.99m,
                    Stock = 25,
                    ImageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=400",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new Product
                {
                    Name = "Auriculares Inalámbricos",
                    Description = "Auriculares con cancelación de ruido",
                    Price = 199.99m,
                    Stock = 30,
                    ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new Product
                {
                    Name = "Tablet 10 pulgadas",
                    Description = "Tablet perfecta para trabajo y entretenimiento",
                    Price = 349.99m,
                    Stock = 15,
                    ImageUrl = "https://images.unsplash.com/photo-1561154464-82e9adf32764?w=400",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new Product
                {
                    Name = "Smart Watch",
                    Description = "Reloj inteligente con monitor de salud",
                    Price = 249.99m,
                    Stock = 20,
                    ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=400",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new Product
                {
                    Name = "Cámara Digital",
                    Description = "Cámara profesional para fotografía",
                    Price = 899.99m,
                    Stock = 8,
                    ImageUrl = "https://images.unsplash.com/photo-1502920917128-1aa500764cbd?w=400",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                }
            };

            context.Products.AddRange(products);
            context.SaveChanges();

            Console.WriteLine($"✅ {products.Length} productos de ejemplo creados");
            Console.WriteLine("🎉 DataSeeder completado exitosamente!");
        }
    }
}