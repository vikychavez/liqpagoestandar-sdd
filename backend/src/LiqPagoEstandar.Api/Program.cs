using Microsoft.EntityFrameworkCore;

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

app.UseAuthorization();

app.MapControllers();

app.Run();
