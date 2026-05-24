using System.Net.Http.Json;
using Core.Modules.Mascotas.Domain;

namespace Client.Services;

public class MascotaService
{
    private readonly HttpClient _http;

    public MascotaService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Mascota>> GetAllAsync()
    {
        try
        {
            var response = await _http.GetFromJsonAsync<List<Mascota>>("api/mascotas");
            return response ?? new List<Mascota>();
        }
        catch
        {
            return new List<Mascota>();
        }
    }

    public async Task<Mascota?> GetByIdAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<Mascota>($"api/mascotas/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> CreateAsync(Mascota mascota)
    {
        var response = await _http.PostAsJsonAsync("api/mascotas", mascota);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(Mascota mascota)
    {
        var response = await _http.PutAsJsonAsync($"api/mascotas/{mascota.IdMascota}", mascota);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/mascotas/{id}");
        return response.IsSuccessStatusCode;
    }
}