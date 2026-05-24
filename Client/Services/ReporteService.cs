using System.Net.Http.Json;
using Core.Modules.Reportes.Domain;

namespace Client.Services;

public class ReporteService
{
    private readonly HttpClient _http;

    public ReporteService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Reporte>> GetAllAsync()
    {
        try
        {
            var response = await _http.GetFromJsonAsync<List<Reporte>>("api/reportes");
            return response ?? new List<Reporte>();
        }
        catch
        {
            return new List<Reporte>();
        }
    }

    public async Task<Reporte?> GetByIdAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<Reporte>($"api/reportes/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> CreateAsync(Reporte reporte)
    {
        var response = await _http.PostAsJsonAsync("api/reportes", reporte);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(Reporte reporte)
    {
        var response = await _http.PutAsJsonAsync($"api/reportes/{reporte.IdReporte}", reporte);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/reportes/{id}");
        return response.IsSuccessStatusCode;
    }
}