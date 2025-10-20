using Libreria.LogicaAccesoDatos;
using Libreria.LogicaAccesoDatos.Repositorios;
using Libreria.LogicaAplicacion.CasosUso.CUEquipo;
using Libreria.LogicaAplicacion.CasosUso.CUMetodoPago;
using Libreria.LogicaAplicacion.CasosUso.CUPagoRegistrado;
using Libreria.LogicaAplicacion.CasosUso.CURol;
using Libreria.LogicaAplicacion.CasosUso.CUTipoGasto;
using Libreria.LogicaAplicacion.CasosUso.CUUsuario;
using Libreria.LogicaAplicacion.ICasosUso.ICUEquipo;
using Libreria.LogicaAplicacion.ICasosUso.ICUMetodoPago;
using Libreria.LogicaAplicacion.ICasosUso.ICUPagoRegistrado;
using Libreria.LogicaAplicacion.ICasosUso.ICURol;
using Libreria.LogicaAplicacion.ICasosUso.ICUTipoGasto;
using Libreria.LogicaAplicacion.ICasosUso.ICUUsuario;
using Libreria.LogicaNegocio.InterfacesRepositorios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configurar la cadena de conexi�n (desde appsettings.json)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
// Registrar el DbContext en el contenedor de servicios 
builder.Services.AddDbContext<AplicationDBContext>(options => options.UseSqlServer(connectionString));


// Add services to the container.
builder.Services.AddControllersWithViews();

// Inyectar los repositorios en el contenedor de servicios
builder.Services.AddScoped<IRepoEquipo, RepoEquipo>();
builder.Services.AddScoped<IRepoMetodoPago, RepoMetodoPago>();

builder.Services.AddScoped<IRepoPagoRegistrado, RepoPagoRegistrado>();
builder.Services.AddScoped<IRepoTipoGasto, RepoTipoGasto>();
builder.Services.AddScoped<IRepoUsuario, RepoUsuario>();
builder.Services.AddScoped<IRepoRol, RepoRol>();
builder.Services.AddScoped<IRepoAuditoria, RepoAuditoria>();



//ID Casos de uso
builder.Services.AddScoped<ICUAltaTipoGasto, CUAltaTipoGasto>();
builder.Services.AddScoped<ICUAltaUsaurio, CUAltaUsuario>();
builder.Services.AddScoped<ICULogin, CULogin>();
builder.Services.AddScoped<ICUListarGastos, CUListarGasto>();
builder.Services.AddScoped<ICUListarUsuarios, CUListarUsuarios>();
builder.Services.AddScoped<ICUObtenerTipoGasto, CUObtenerTipoGasto>();
builder.Services.AddScoped<ICUEditarTipoGasto, CUEditarTipoGasto>();
builder.Services.AddScoped<ICUEliminarGasto, CUEliminarGasto>();
builder.Services.AddScoped<ICUAltaRol, CUAltaRol>();
builder.Services.AddScoped<ICUObtenerRoles, CUObtenerRoles>();
builder.Services.AddScoped<ICUAltaEquipo, CUAltaEquipo>();
builder.Services.AddScoped<ICUObtenerEquipos, CUObtenerEquipos>();
builder.Services.AddScoped<ICUAltaMetodoPago, CUAltaMetodoPago>();
builder.Services.AddScoped<ICUObtenerMetodos, CUObtenerMetodos>();
builder.Services.AddScoped<ICUAltaPago, CUAltaPago>();
builder.Services.AddScoped<ICUListarPagosMensuales, CUListarPagosMensuales>();
builder.Services.AddScoped<ICUObtenerUsauriosConPago, CUObtenerUsuariosConPago>();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// 👇 La sesión debe ir antes del routing
app.UseSession();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
