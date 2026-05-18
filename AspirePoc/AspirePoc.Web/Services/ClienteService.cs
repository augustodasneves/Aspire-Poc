using AspirePoc.Web.Models;
using System.Net.Http.Json;

namespace AspirePoc.Web.Services;

public class ClienteService
{
    private readonly HttpClient _httpClient;

    public ClienteService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Cliente>?> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Cliente>>("api/clientes");
    }

    public async Task<Cliente?> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Cliente>($"api/clientes/{id}");
    }

    public async Task CreateAsync(Cliente cliente)
    {
        var response = await _httpClient.PostAsJsonAsync("api/clientes", cliente);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateAsync(int id, Cliente cliente)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/clientes/{id}", cliente);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/clientes/{id}");
        response.EnsureSuccessStatusCode();
    }
}
