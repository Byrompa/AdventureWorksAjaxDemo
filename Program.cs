using AdventureWorksAjaxDemo.Models;   
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ✅ Configurar DbContext con la cadena de conexión a Azure SQL
builder.Services.AddDbContext<AdventureWorksContext>(options =>
    options.UseSqlServer("Server=srv-netcore.database.windows.net;Database=adventureworkslt;User Id=PrograAvanzada202502User05;Password=MyVeryStr0ngP@ssw0rd1!;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"));

builder.Services.AddControllersWithViews();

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

// ✅ Controlador por defecto al maestro-detalle
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=ProductsPerCategory}/{action=Index}/{id?}");

app.Run();
