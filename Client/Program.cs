using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Client;
using Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// URL de tu API (la misma que ya tienes corriendo)
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5112") });

// Registrar los Services nuevos
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<MascotaService>();
builder.Services.AddScoped<ReporteService>();
builder.Services.AddScoped<SolicitudService>();
builder.Services.AddScoped<AdopcionService>();

await builder.Build().RunAsync();