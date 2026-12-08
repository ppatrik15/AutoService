using AutoService.Contracts.Customers;

namespace AutoService.Api.Services;

public interface ICustomerService
{
    Task<GetCustomersResponse> GetAllAsync();
    Task<GetCustomerResponse> GetByIdAsync(Guid id);
    Task<CreateCustomerResponse> CreateAsync(CreateCustomerRequest request);
    Task UpdateAsync(Guid id, UpdateCustomerRequest request);
    Task DeleteAsync(Guid id);   
}