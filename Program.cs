using CoffeeShopApp.Data;
using CoffeeShopApp.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

// 🧠 Add session and memory cache
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// 🧠 Enable sessions
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ☕ Seed sample data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Coffees.Any())
    {
        db.Coffees.AddRange(
            new Coffee { Name = "Espresso", Description = "Strong and bold", Price = 120, ImageUrl = "/images/espresso.jpg" },
            new Coffee { Name = "Cappuccino", Description = "Smooth and creamy", Price = 150, ImageUrl = "/images/cappuccino.jpg" },
            new Coffee { Name = "Latte", Description = "Light and milky", Price = 130, ImageUrl = "/images/latte.jpg" }
        );
        db.SaveChanges();
    }
}

app.Run();
