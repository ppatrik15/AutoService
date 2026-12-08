using System.Net.Http.Json;
using AutoService.Contracts.Customers;

namespace AutoService.Frontend.Services;

public class CustomerApiClient
{
    private readonly HttpClient _http;

    public CustomerApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<GetCustomersResponse> GetAllAsync()
    {
        var response = await _http.GetFromJsonAsync<GetCustomersResponse>("api/customers");
        return response ?? new GetCustomersResponse();
    }

    public async Task<GetCustomerResponse?> GetByIdAsync(Guid id)
    {
        return await _http.GetFromJsonAsync<GetCustomerResponse>($"api/customers/{id}");
    }

    public async Task<CreateCustomerResponse?> CreateAsync(CreateCustomerRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/customers", request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CreateCustomerResponse>();
    }

    public async Task UpdateAsync(Guid id, UpdateCustomerRequest request)
    {
        var response = await _http.PutAsJsonAsync($"api/customers/{id}", request);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"api/customers/{id}");
        response.EnsureSuccessStatusCode();
    }
}