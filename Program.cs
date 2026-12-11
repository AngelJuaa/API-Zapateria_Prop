using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Zapateria.DTOs;
using Zapateria.Models;
using Zapateria.Repository;
using Zapateria.Services;
using Zapateria.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<StoreContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("StoreConnection")));

// Singleton: no guarda estado por petición, una sola instancia para toda la aplicación.
builder.Services.AddSingleton<ITokenService, TokenService>();

// Scoped: una instancia por petición, igual que el DbContext.
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddKeyedScoped<ICommonService<ProveedorDto, ProveedorInsertDto, ProveedorUpdateDto>, ProveedorService>("proveedorService");
builder.Services.AddKeyedScoped<ICommonService<MarcaDto, MarcaInsertDto, MarcaUpdateDto>, MarcaService>("marcaService");
builder.Services.AddKeyedScoped<ICommonService<CategoriaDto, CategoriaInsertDto, CategoriaUpdateDto>, CategoriaService>("categoriaService");
builder.Services.AddKeyedScoped<ICommonService<ZapatoDto, ZapatoInsertDto, ZapatoUpdateDto>, ZapatoService>("zapatoService");
builder.Services.AddKeyedScoped<ICommonService<InventarioDto, InventarioInsertDto, InventarioUpdateDto>, InventarioService>("inventarioService");
builder.Services.AddKeyedScoped<ICommonService<VentaDto, VentaInsertDto, VentaUpdateDto>, VentaService>("ventaService");

builder.Services.AddScoped<IValidator<LoginDto>, LoginValidator>();
builder.Services.AddScoped<IValidator<ProveedorInsertDto>, ProveedorInsertValidator>();
builder.Services.AddScoped<IValidator<ProveedorUpdateDto>, ProveedorUpdateValidator>();
builder.Services.AddScoped<IValidator<MarcaInsertDto>, MarcaInsertValidator>();
builder.Services.AddScoped<IValidator<MarcaUpdateDto>, MarcaUpdateValidator>();
builder.Services.AddScoped<IValidator<CategoriaInsertDto>, CategoriaInsertValidator>();
builder.Services.AddScoped<IValidator<CategoriaUpdateDto>, CategoriaUpdateValidator>();
builder.Services.AddScoped<IValidator<ZapatoInsertDto>, ZapatoInsertValidator>();
builder.Services.AddScoped<IValidator<ZapatoUpdateDto>, ZapatoUpdateValidator>();
builder.Services.AddScoped<IValidator<InventarioInsertDto>, InventarioInsertValidator>();
builder.Services.AddScoped<IValidator<InventarioUpdateDto>, InventarioUpdateValidator>();
builder.Services.AddScoped<IValidator<VentaInsertDto>, VentaInsertValidator>();
builder.Services.AddScoped<IValidator<VentaUpdateDto>, VentaUpdateValidator>();

// Transient: AddHttpClient crea el servicio cada vez que se solicita.
builder.Services.AddHttpClient<ITipoCambioService, TipoCambioService>(client =>
{
    var baseUrl = builder.Configuration["ExchangeApi:BaseUrl"]
        ?? throw new InvalidOperationException("Falta ExchangeApi:BaseUrl en la configuración.");
    client.BaseAddress = new Uri(baseUrl);
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtKey = builder.Configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Falta Jwt:Key en la configuración.");

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend", policy =>
        policy.WithOrigins(origins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddControllers(options =>
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .ConfigureApiBehaviorOptions(options =>
        options.InvalidModelStateResponseFactory = context =>
            new BadRequestObjectResult(context.ModelState
                .Where(entry => entry.Value?.Errors.Count > 0)
                .Select(entry => new
                {
                    propertyName = entry.Key,
                    errorMessage = "El valor enviado no es válido o tiene un formato incorrecto."
                })));

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("PermitirFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
