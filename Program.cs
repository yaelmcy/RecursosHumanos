using NexusHR.Repositories;
using NexusHR.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();



builder.Services.AddScoped<UsuarioService>();

builder.Services.AddScoped<EmpleadoService>();

builder.Services.AddScoped<VacacionService>();

builder.Services.AddScoped<AsistenciaService>();

builder.Services.AddScoped<ReporteService>();

builder.Services.AddScoped<JwtService>();


builder.Services.AddScoped<
IEmpleadoRepository,
EmpleadoRepository>();

builder.Services.AddScoped<
IUsuarioRepository,
UsuarioRepository>();
