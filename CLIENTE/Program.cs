using CLIENTE.Services;

var builder = WebApplication.CreateBuilder(args);

// ? Configuración de APIs desde appsettings.json
var apiBaseUrlVehiculos = builder.Configuration["ApiSettings:ApiBaseUrlVehiculos"];
var apiBaseUrlProductos = builder.Configuration["ApiSettings:ApiBaseUrlProductos"];

// ? Registrar servicios HttpClient
builder.Services.AddHttpClient<VehiculoService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrlVehiculos);
});

builder.Services.AddHttpClient<ProductoService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrlProductos);
});

// ? MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ? Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// ? Ruta por defecto ? Vehículos (puedes cambiar a Products si prefieres)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Vehiculos}/{action=Index}/{id?}");

app.Run();
