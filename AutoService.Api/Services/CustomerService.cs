using AutoService.Api.Entities;
using AutoService.Api.Repositories;
using AutoService.Contracts.Customers;

namespace AutoService.Api.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<GetCustomersResponse> GetAllAsync()
    {
        var customers = await _customerRepository.GetAllAsync();

        return new GetCustomersResponse
        {
            Customers = customers.Select(MapToDto).ToList()
        };
    }

    public async Task<GetCustomerResponse> GetByIdAsync(Guid id)
    {
        var customer = await _customerRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Customer cannot be found (ID: {id}).");

        return new GetCustomerResponse
        {
            Customer = MapToDto(customer)
        };
    }

    public async Task<CreateCustomerResponse> CreateAsync(CreateCustomerRequest request)
    {
        var customer = new Customer
        {
            Name = request.Name.Trim(),
            Address = request.Address.Trim(),
            Email = request.Email.Trim()
        };

        var created = await _customerRepository.AddAsync(customer);

        return new CreateCustomerResponse
        {
            Id = created.Id
        };
    }

    public async Task UpdateAsync(Guid id, UpdateCustomerRequest request)
    {
        var customer = await _customerRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Customer cannot be found (ID: {id}).");

        customer.Name = request.Name.Trim();
        customer.Address = request.Address.Trim();
        customer.Email = request.Email.Trim();

        await _customerRepository.UpdateAsync(customer);
    }

    public async Task DeleteAsync(Guid id)
    {
        var customer = await _customerRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Customer cannot be found (ID: {id}).");

        await _customerRepository.DeleteAsync(customer);
    }

    private static CustomerDto MapToDto(Customer customer) => new()
    {
        Id = customer.Id,
        Name = customer.Name,
        Address = customer.Address,
        Email = customer.Email
    };
}