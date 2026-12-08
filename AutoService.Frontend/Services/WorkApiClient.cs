using System.Net.Http.Json;
using AutoService.Contracts.Works;

namespace AutoService.Frontend.Services;

public class WorkApiClient
{
    private readonly HttpClient _http;

    public WorkApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<GetWorksResponse> GetAllAsync()
    {
        var response = await _http.GetFromJsonAsync<GetWorksResponse>("api/works");
        return response ?? new GetWorksResponse();
    }

    public async Task<GetWorkResponse?> GetByIdAsync(Guid id)
    {
        return await _http.GetFromJsonAsync<GetWorkResponse>($"api/works/{id}");
    }

    public async Task<CreateWorkResponse?> CreateAsync(CreateWorkRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/works", request);
        await EnsureSuccessOrThrowMessageAsync(response);
        return await response.Content.ReadFromJsonAsync<CreateWorkResponse>();
    }

    public async Task UpdateAsync(Guid id, UpdateWorkRequest request)
    {
        var response = await _http.PutAsJsonAsync($"api/works/{id}", request);
        await EnsureSuccessOrThrowMessageAsync(response);
    }

    public async Task DeleteAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"api/works/{id}");
        response.EnsureSuccessStatusCode();
    }

    private static async Task EnsureSuccessOrThrowMessageAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        var error = await response.Content.ReadFromJsonAsync<ApiError>();
        throw new InvalidOperationException(error?.Message ?? "An unexpected error occurred.");
    }

    private sealed record ApiError(string? Message);
}