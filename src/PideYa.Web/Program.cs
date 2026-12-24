using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using PideYa.Application;
using PideYa.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Entrar";
        options.Cookie.Name = "PideYa.Sesion";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });
builder.Services.AddAuthorization();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddDbContext<PideYaDb>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("PideYa")
        ?? throw new InvalidOperationException("Falta la conexión PideYa.")));
builder.Services.AddScoped<IPedidoRepository, PedidoRepositoryEf>();
builder.Services.AddScoped<IPedidoService, PedidoService>();

var app = builder.Build();
if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Cuenta/Error");
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Pedidos}/{action=Crear}/{id?}");

using (var scope = app.Services.CreateScope())
    await DatosDemo.InicializarAsync(scope.ServiceProvider.GetRequiredService<PideYaDb>(), TimeProvider.System);

app.Run();
