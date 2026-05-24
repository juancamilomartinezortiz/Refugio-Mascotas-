using System.Net.Http.Json;
using Core.Modules.Usuarios.Domain;

namespace Client.Services;

public class UsuarioService
{
    private readonly HttpClient _http;

    public UsuarioService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Usuario>> GetAllAsync()
    {
        try
        {
            var response = await _http.GetFromJsonAsync<List<Usuario>>("api/usuarios");
            return response ?? new List<Usuario>();
        }
        catch
        {
            return new List<Usuario>();
        }
    }

    public async Task<Usuario?> GetByIdAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<Usuario>($"api/usuarios/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> CreateAsync(Usuario usuario)
    {
        var response = await _http.PostAsJsonAsync("api/usuarios", usuario);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(Usuario usuario)
    {
        var response = await _http.PutAsJsonAsync($"api/usuarios/{usuario.IdUsuario}", usuario);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/usuarios/{id}");
        return response.IsSuccessStatusCode;
    }
}