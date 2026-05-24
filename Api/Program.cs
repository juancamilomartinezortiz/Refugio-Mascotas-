using Core.Shared.Interfaces;
using Core.Shared.Infrastructure;

// Namespaces de Usuarios
using Core.Modules.Usuarios.Domain;
using Core.Modules.Usuarios.Application;
using Core.Modules.Usuarios.Infrastructure;
using Core.Modules.Usuarios.Application.UseCases;

// Namespaces de Mascotas
using Core.Modules.Mascotas.Domain;
using Core.Modules.Mascotas.Application;
using Core.Modules.Mascotas.Infrastructure;
using Core.Modules.Mascotas.Application.UseCases;

// Namespaces de Reportes
using Core.Modules.Reportes.Domain;
using Core.Modules.Reportes.Application;
using Core.Modules.Reportes.Infrastructure;
using Core.Modules.Reportes.Application.UseCases;

// Namespaces de Solicitudes
using Core.Modules.Solicitudes.Domain;
using Core.Modules.Solicitudes.Application;
using Core.Modules.Solicitudes.Infrastructure;
using Core.Modules.Solicitudes.Application.UseCases;

// Namespaces de Adopciones
using Core.Modules.Adopciones.Domain;
using Core.Modules.Adopciones.Application;
using Core.Modules.Adopciones.Infrastructure;
using Core.Modules.Adopciones.Application.UseCases;

using Scalar.AspNetCore;
using Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURACION DE PRUEBAS (Scalar/OpenAPI) ---
builder.Services.AddOpenApi();

// --- 2. INYECCION DE DEPENDENCIAS ---
builder.Services.AddScoped<IDapperHelper, DapperHelper>();

// Modulo Usuarios
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<GetAllUsuariosUseCase>();
builder.Services.AddScoped<GetUsuarioByIdUseCase>();
builder.Services.AddScoped<CreateUsuarioUseCase>();
builder.Services.AddScoped<UpdateUsuarioUseCase>();
builder.Services.AddScoped<DeleteUsuarioUseCase>();

// Modulo Mascotas
builder.Services.AddScoped<IMascotaRepository, MascotaRepository>();
builder.Services.AddScoped<GetAllMascotasUseCase>();
builder.Services.AddScoped<GetMascotaByIdUseCase>();
builder.Services.AddScoped<CreateMascotaUseCase>();
builder.Services.AddScoped<UpdateMascotaUseCase>();
builder.Services.AddScoped<DeleteMascotaUseCase>();

// Modulo Reportes
builder.Services.AddScoped<IReporteRepository, ReporteRepository>();
builder.Services.AddScoped<GetAllReportesUseCase>();
builder.Services.AddScoped<GetReporteByIdUseCase>();
builder.Services.AddScoped<CreateReporteUseCase>();
builder.Services.AddScoped<UpdateReporteUseCase>();
builder.Services.AddScoped<DeleteReporteUseCase>();

// Modulo Solicitudes
builder.Services.AddScoped<ISolicitudRepository, SolicitudRepository>();
builder.Services.AddScoped<GetAllSolicitudesUseCase>();
builder.Services.AddScoped<GetSolicitudByIdUseCase>();
builder.Services.AddScoped<CreateSolicitudUseCase>();
builder.Services.AddScoped<UpdateSolicitudUseCase>();
builder.Services.AddScoped<DeleteSolicitudUseCase>();

// Modulo Adopciones
builder.Services.AddScoped<IAdopcionRepository, AdopcionRepository>();
builder.Services.AddScoped<GetAllAdopcionesUseCase>();
builder.Services.AddScoped<GetAdopcionByIdUseCase>();
builder.Services.AddScoped<CreateAdopcionUseCase>();
builder.Services.AddScoped<UpdateAdopcionUseCase>();
builder.Services.AddScoped<DeleteAdopcionUseCase>();


// CORS para permitir conexion desde el frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


var app = builder.Build();

app.UseCors("PermitirTodo");

// --- 3. ACTIVAR INTERFAZ DE PRUEBAS ---
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("API Refugio de Mascotas");
    });
}

// Redireccion automatica de la raiz a Scalar
app.MapGet("/", () => Results.Redirect("/scalar/v1"));

// --- 4. MAPEO DE ENDPOINTS MODULARES ---
app.MapUsuarioEndpoints();
app.MapMascotaEndpoints();
app.MapReporteEndpoints();
app.MapSolicitudEndpoints();
app.MapAdopcionEndpoints();

app.Run();