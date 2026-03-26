using Areyes.BaseDedatos;
using AReyes.Services.Implementations;
using AReyes.Services.Interfaces;
using AReyes.Repositories.Implementations;
using AReyes.Repositories.Interfaces;
using MercadoPago.Config;  // Necesario para Mercado Pago
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer; // NUEVO - Para autenticación JWT
using Microsoft.IdentityModel.Tokens; // NUEVO - Para validación de tokens
using System.Text; // NUEVO - Para codificación de la clave secreta

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();

//TOKEN DE PRUEBA
MercadoPagoConfig.AccessToken = "APP_USR-3197564777341886-111819-8cc55247c9a031465af2739e35508fa1-2998107280";

// Add services to the container.
builder.Services.AddDbContext<AbarrotesReyesContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnectionString"))
    .LogTo(Console.WriteLine, LogLevel.Information)
    .EnableSensitiveDataLogging()
);

builder.Services.AddScoped<IEmpleadoService, EmpleadoService>();
builder.Services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IProveedorService, ProveedorService>();
builder.Services.AddScoped<IProveedorRepository, ProveedorRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<IImagenService, ImagenService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<ILoginClienteService, LoginClienteService>();
builder.Services.AddHttpContextAccessor();

//MERCADO PAGO
builder.Services.AddScoped<IPagoService, PagoService>();
builder.Services.AddScoped<IPagoRepository, PagoRepository>();

// NUEVO - Registrar servicio JWT
builder.Services.AddScoped<IJwtService, JwtService>();

// NUEVO - Configurar autenticación JWT
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

// NUEVO - Configurar políticas de autorización
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("EmpleadoOnly", policy =>
        policy.RequireClaim("TipoUsuario", "Empleado"));

    options.AddPolicy("ClienteOnly", policy =>
        policy.RequireClaim("TipoUsuario", "Cliente"));
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors();
app.UseHttpsRedirection();
app.UseStaticFiles();

// NUEVO - Middleware de autenticación (DEBE ir ANTES de Authorization)
app.UseAuthentication();

app.UseAuthorization();
app.MapControllers();
app.Run();