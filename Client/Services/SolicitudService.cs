using System.Net.Http.Json;
using Core.Modules.Solicitudes.Domain;

namespace Client.Services;

public class SolicitudService
{
    private readonly HttpClient _http;

    public SolicitudService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Solicitud>> GetAllAsync()
    {
        try
        {
            var response = await _http.GetFromJsonAsync<List<Solicitud>>("api/solicitudes");
            return response ?? new List<Solicitud>();
        }
        catch
        {
            return new List<Solicitud>();
        }
    }

    public async Task<Solicitud?> GetByIdAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<Solicitud>($"api/solicitudes/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> CreateAsync(Solicitud solicitud)
    {
        var response = await _http.PostAsJsonAsync("api/solicitudes", solicitud);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(Solicitud solicitud)
    {
        var response = await _http.PutAsJsonAsync($"api/solicitudes/{solicitud.IdSolicitud}", solicitud);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/solicitudes/{id}");
        return response.IsSuccessStatusCode;
    }
}