using Microsoft.AspNetCore.Authentication.Cookies;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Agregar soporte para sesiones
builder.Services.AddDistributedMemoryCache();  // Configuración para el almacenamiento de sesiones
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);  // Define el tiempo de expiración de la sesión
    options.Cookie.HttpOnly = true;                  // El cookie será accesible solo por HTTP
    options.Cookie.IsEssential = true;               // Esencial para el funcionamiento de la aplicación
});

//========================================================
// Añadir servicios al contenedor
// Agregar los controladores y vistas
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// Configuración de autenticación
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Index";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.AccessDeniedPath = "/Sale/Index";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Para HTTPS
        options.Cookie.SameSite = SameSiteMode.Strict;
    });


var app = builder.Build();

// Configurar la tubería de solicitudes HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

// Habilitar sesiones
app.UseSession();  // Esta línea habilita el uso de sesiones
app.UseAuthentication();
app.UseAuthorization();


// Configurar las rutas predeterminadas de los controladores
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Sale}/{action=Index}/{id?}");

app.Run();
