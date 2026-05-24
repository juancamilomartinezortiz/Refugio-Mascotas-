using System.Net.Http.Json;
using Core.Modules.Adopciones.Domain;

namespace Client.Services;

public class AdopcionService
{
    private readonly HttpClient _http;

    public AdopcionService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Adopcion>> GetAllAsync()
    {
        try
        {
            var response = await _http.GetFromJsonAsync<List<Adopcion>>("api/adopciones");
            return response ?? new List<Adopcion>();
        }
        catch
        {
            return new List<Adopcion>();
        }
    }

    public async Task<Adopcion?> GetByIdAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<Adopcion>($"api/adopciones/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> CreateAsync(Adopcion adopcion)
    {
        var response = await _http.PostAsJsonAsync("api/adopciones", adopcion);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(Adopcion adopcion)
    {
        var response = await _http.PutAsJsonAsync($"api/adopciones/{adopcion.IdAdopcion}", adopcion);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/adopciones/{id}");
        return response.IsSuccessStatusCode;
    }
}