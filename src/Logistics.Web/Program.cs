using System.Text;
using Logistics.Application.Abstractions;
using Logistics.Application.Shipments;
using Logistics.Domain.Services;
using Logistics.Infrastructure.Persistence;
using Logistics.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var cfg = builder.Configuration;

// ====================================================================
//  EL HÍBRIDO EN UNA LÍNEA:
//  AddControllersWithViews() habilita TANTO los controladores de API
//  (que devuelven JSON) COMO las vistas Razor (que renderizan HTML).
//  Un solo proyecto sirve las dos caras.
// ====================================================================
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var conn = cfg.GetConnectionString("Default") ?? "Host=db;Database=logistics;Username=postgres;Password=postgres";
var jwtKey = cfg["Jwt:Key"] ?? "dev-only-super-secret-key-change-me-please-32b";
var jwtIssuer = cfg["Jwt:Issuer"] ?? "logistics.web";

builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(conn));
builder.Services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

builder.Services.AddScoped<DriverSchedulingService>();
builder.Services.AddScoped<CreateShipmentHandler>();
builder.Services.AddScoped<AssignShipmentHandler>();
builder.Services.AddScoped<IPricingService, PricingService>();
builder.Services.AddSingleton<IJwtTokenGenerator>(_ => new JwtTokenGenerator(jwtKey, jwtIssuer));
builder.Services.AddHttpClient<IDeliveryValidator, HttpDeliveryValidator>(c =>
    c.BaseAddress = new Uri(cfg["Services:AiValidation"] ?? "http://ai-validation:8000"));
builder.Services.AddHttpClient<INotificationService, HttpNotificationService>(c =>
    c.BaseAddress = new Uri(cfg["Services:Notifications"] ?? "http://notifications:3000"));

// ====================================================================
//  DOBLE AUTENTICACIÓN — la decisión técnica más interesante del híbrido
//  - JWT  -> para la API REST (cliente, conductor). Stateless, ideal móvil.
//  - Cookie -> para los paneles MVC (operador, admin). Sesión de navegador.
//  Ambos esquemas conviven. Cada controlador declara cuál exige.
// ====================================================================
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opt =>
    {
        opt.LoginPath = "/Account/Login";
        opt.AccessDeniedPath = "/Account/Login";
    })
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, ValidIssuer = jwtIssuer,
            ValidateAudience = true, ValidAudience = jwtIssuer,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Migra + siembra la BD al arrancar (la base se crea sola).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var strategy = cfg["DB_INIT_STRATEGY"] ?? "migrate";
    if (strategy == "ensure") db.Database.EnsureCreated(); else db.Database.Migrate();
    DbSeeder.Seed(db);
}

app.UseMiddleware<Logistics.Web.Middleware.ExceptionMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// API REST: por atributos [Route("api/...")] en los controladores.
app.MapControllers();
// MVC: enrutamiento clásico para los paneles internos.
app.MapControllerRoute(name: "default", pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
