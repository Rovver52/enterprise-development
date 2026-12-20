using System.Net.Http.Json;
using CarWash.Contracts.Services;

namespace CarWash.Wasm.Api;

/// <summary>Общие HTTP-операции для ресурсов с одинаковыми маршрутами CRUD.</summary>
internal sealed class CrudClient<TRequest, TResponse>(HttpClient http, string route) : ICrudService<TRequest, TResponse>
{
    public Task<IReadOnlyList<TResponse>> GetAllAsync(CancellationToken cancellationToken = default) =>
        http.ReadAsync<IReadOnlyList<TResponse>>(route, cancellationToken);

    public Task<TResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        http.ReadAsync<TResponse>($"{route}/{id}", cancellationToken);

    public async Task<TResponse> CreateAsync(TRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await http.PostAsJsonAsync(route, request, cancellationToken);
        return await response.ReadBodyAsync<TResponse>(cancellationToken);
    }

    public async Task UpdateAsync(int id, TRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await http.PutAsJsonAsync($"{route}/{id}", request, cancellationToken);
        await response.CheckStatusAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await http.DeleteAsync($"{route}/{id}", cancellationToken);
        await response.CheckStatusAsync(cancellationToken);
    }
}
