using LiqPagoEstandar.Infrastructure.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

// QuestPDF Community License: gratuita para individuos/organizaciones con ingresos
// anuales menores a USD 1M (https://www.questpdf.com/license/) — revisar si el
// estudio contable supera ese umbral antes de producción.
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

// Carga backend/.env (no versionado) en variables de entorno del proceso para
// desarrollo local. En producción los secretos se inyectan como variables de
// entorno reales del sistema/contenedor; nunca se hardcodean (Principio IV).
var envFile = Path.Combine(Directory.GetCurrentDirectory(), "..", "..", ".env");
if (File.Exists(envFile))
{
    DotNetEnv.Env.Load(envFile);
}

var builder = WebApplication.CreateBuilder(args);

// Logging estructurado (JSON) para que los logs sean parseables por herramientas de
// observabilidad externas, en vez de texto plano de consola.
builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(options =>
{
    options.IncludeScopes = true;
    options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
});

// Add services to the container.

builder.Services.AddDbContext<LiqPagoEstandar.Infrastructure.Persistence.LiqPagoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<LiqPagoEstandar.Application.Auth.IUsuarioRepository,
    LiqPagoEstandar.Infrastructure.Persistence.Repositories.UsuarioRepository>();
builder.Services.AddScoped<LiqPagoEstandar.Application.Auth.AuthService>();
builder.Services.AddSingleton<JwtTokenService>();

builder.Services.AddScoped<LiqPagoEstandar.Application.Clientes.IClienteRepository,
    LiqPagoEstandar.Infrastructure.Persistence.Repositories.ClienteRepository>();
builder.Services.AddScoped<LiqPagoEstandar.Application.Clientes.ClienteService>();

builder.Services.AddScoped<LiqPagoEstandar.Application.Categorias.ICategoriaRepository,
    LiqPagoEstandar.Infrastructure.Persistence.Repositories.CategoriaRepository>();
builder.Services.AddScoped<LiqPagoEstandar.Application.Categorias.CategoriaService>();

builder.Services.AddScoped<LiqPagoEstandar.Application.Personal.IPersonalRepository,
    LiqPagoEstandar.Infrastructure.Persistence.Repositories.PersonalRepository>();
builder.Services.AddScoped<LiqPagoEstandar.Application.Personal.PersonalService>();

builder.Services.AddScoped<LiqPagoEstandar.Application.Novedades.INovedadRepository,
    LiqPagoEstandar.Infrastructure.Persistence.Repositories.NovedadRepository>();
builder.Services.AddScoped<LiqPagoEstandar.Application.Novedades.NovedadService>();

builder.Services.AddScoped<LiqPagoEstandar.Application.ZonasDesfavorables.IZonaDesfavorableRepository,
    LiqPagoEstandar.Infrastructure.Persistence.Repositories.ZonaDesfavorableRepository>();
builder.Services.AddScoped<LiqPagoEstandar.Application.ZonasDesfavorables.ZonaDesfavorableService>();

builder.Services.AddScoped<LiqPagoEstandar.Application.Parametros.IParametroRegulatorioRepository,
    LiqPagoEstandar.Infrastructure.Persistence.Repositories.ParametroRegulatorioRepository>();
builder.Services.AddScoped<LiqPagoEstandar.Application.Parametros.ParametroRegulatorioService>();

builder.Services.AddScoped<LiqPagoEstandar.Application.Resumenes.IResumenRepository,
    LiqPagoEstandar.Infrastructure.Persistence.Repositories.ResumenRepository>();
builder.Services.AddScoped<LiqPagoEstandar.Application.Resumenes.IResumenPdfGenerator,
    LiqPagoEstandar.Infrastructure.Pdf.ResumenPdfGenerator>();
builder.Services.AddScoped<LiqPagoEstandar.Application.Resumenes.ResumenService>();
builder.Services.AddScoped<LiqPagoEstandar.Application.Resumenes.IEmailSender,
    LiqPagoEstandar.Infrastructure.Email.SmtpEmailSender>();
builder.Services.AddScoped<LiqPagoEstandar.Application.Resumenes.EnvioResumenService>();

var jwtSigningKey = builder.Configuration["Jwt:SigningKey"]
    ?? throw new InvalidOperationException("Falta configurar Jwt:SigningKey");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtSigningKey)),
            ClockSkew = TimeSpan.Zero
        };
    });

// Toda ruta requiere autenticación por defecto salvo que el controlador/acción tenga
// [AllowAnonymous] (ej. AuthController) — Historia 9, "sin token no hay acceso".
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<LiqPagoEstandar.Api.Middleware.ErrorHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Expuesto para que WebApplicationFactory<Program> pueda usarse en los tests de
// integracion (backend/tests/LiqPagoEstandar.Api.Tests).
public partial class Program
{
}
