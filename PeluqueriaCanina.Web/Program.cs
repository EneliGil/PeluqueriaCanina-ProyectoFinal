using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;

// Cultura fija: el peso se escribe con punto decimal (25.5) en cualquier computadora
var cultura = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

var builder = WebApplication.CreateBuilder(args);

// URL fija para que las pruebas de Selenium sepan dónde está la app
builder.WebHost.UseUrls("http://localhost:5080");

builder.Services.AddControllersWithViews();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones => { opciones.LoginPath = "/Account/Login"; });

var app = builder.Build();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Duenos}/{action=Index}/{id?}");

app.Run();
