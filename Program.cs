using Api_arquitectura.Data;
using Api_arquitectura.Repositories;
using Api_arquitectura.Services;
using ApiInfraestructura.Repositories;
using ApiInfraestructura.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------
// 1. Habilitar CORS global
// ------------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ------------------------------
// 2. Configurar Entity Framework
// ------------------------------
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ------------------------------
// 3. Registrar servicios y repositorios
// ------------------------------
builder.Services.AddScoped<IEmpresaRepository, EmpresaRepository>();
builder.Services.AddScoped<IEmpresaService, EmpresaService>();
builder.Services.AddScoped<ICargoRepository, CargoRepository>();
builder.Services.AddScoped<ICargoService, CargoService>();
builder.Services.AddScoped<IDispositivoRepository, DispositivoRepository>();
builder.Services.AddScoped<IDispositivoService, DispositivoService>();
builder.Services.AddScoped<IMarcaRespository, MarcaRepository>();
builder.Services.AddScoped<IMarcaService, MarcaService>();
builder.Services.AddScoped<IIncident_typeRespository, Incident_typeRepository>();
builder.Services.AddScoped<IIncident_typeService, Incident_typeService>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IAsignacionRepository, AsignacionRepository>();
builder.Services.AddScoped<IAsignacionService, AsignacionService>();
builder.Services.AddScoped<IIncidentRepository, IncidentRepository>();
builder.Services.AddScoped<IIncidentService, IncidentService>();
builder.Services.AddScoped<IActualizacionRepository, ActualizacionRepository>();
builder.Services.AddScoped<IActualizacionService, ActualizacionService>();

// Registrar servicios de Equipo
builder.Services.AddScoped<Api_arquitectura.Repositories.IEquipoRepository, Api_arquitectura.Repositories.EquipoRepository>();
builder.Services.AddScoped<Api_arquitectura.Services.IEquipoService, Api_arquitectura.Services.EquipoService>();

// ------------------------------
// 4. Configuración de Swagger
// ------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "API Infraestructura Serviam S.A.",
        Version = "v1"
    });
});

// ✅ Registrar controladores
builder.Services.AddControllers();

// ------------------------------
// 5. Construcción de la app
// ------------------------------
var app = builder.Build();

// ------------------------------
// 6. Middleware de CORS
// ------------------------------
app.UseCors("PermitirTodo");

// ------------------------------
// 7. Middleware de Swagger
// ------------------------------
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Infraestructura Serviam S.A. v1");
    c.RoutePrefix = string.Empty; // Swagger será visible directamente en https://localhost:7240
});

// ------------------------------
// 8. Middleware adicional
// ------------------------------
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// ------------------------------
// 9. Ejecutar aplicación
// ------------------------------
app.Run();
