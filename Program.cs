using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MiniEcommerce.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSession(Options =>
{
    Options.IdleTimeout = TimeSpan.FromMinutes(30);
    Options.Cookie.HttpOnly = true;
    Options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.UseSession();

// ✅ CONFIGURACIÓN DEL SEEDER - Versión Mejorada
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        
        Console.WriteLine("🔍 Verificando base de datos...");
        
        // Aplicar migraciones pendientes
        if (context.Database.GetPendingMigrations().Any())
        {
            Console.WriteLine("📦 Aplicando migraciones pendientes...");
            context.Database.Migrate();
            Console.WriteLine("✅ Migraciones aplicadas");
        }
        
        // Ejecutar el seeder
        Console.WriteLine("🌱 Ejecutando DataSeeder...");
        DataSeeder.Initialize(context);
        
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "❌ Error occurred while seeding the database.");
        Console.WriteLine($"❌ Error en el seeder: {ex.Message}");
    }
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();
