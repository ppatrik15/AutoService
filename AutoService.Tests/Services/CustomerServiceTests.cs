using AutoService.Api.Entities;
using AutoService.Api.Repositories;
using AutoService.Api.Services;
using AutoService.Contracts.Customers;
using NSubstitute;

namespace AutoService.Tests.Services;

public class CustomerServiceTests
{
    private readonly ICustomerRepository _customerRepository;
    private readonly CustomerService _sut;

    public CustomerServiceTests()
    {
        _customerRepository = Substitute.For<ICustomerRepository>();
        _sut = new CustomerService(_customerRepository);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedCustomers()
    {
        var customers = new List<Customer>
        {
            new() { Id = Guid.NewGuid(), Name = "Kovács János", Address = "Debrecen", Email = "janos@test.hu" },
            new() { Id = Guid.NewGuid(), Name = "Nagy Anna", Address = "Budapest", Email = "anna@test.hu" }
        };
        _customerRepository.GetAllAsync().Returns(customers);

        var result = await _sut.GetAllAsync();

        Assert.Equal(2, result.Customers.Count);
        Assert.Equal("Kovács János", result.Customers[0].Name);
        Assert.Equal("anna@test.hu", result.Customers[1].Email);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingCustomer_ReturnsMappedDto()
    {
        var id = Guid.NewGuid();
        var customer = new Customer { Id = id, Name = "Kovács János", Address = "Debrecen", Email = "janos@test.hu" };
        _customerRepository.GetByIdAsync(id).Returns(customer);

        var result = await _sut.GetByIdAsync(id);

        Assert.Equal(id, result.Customer.Id);
        Assert.Equal("Kovács János", result.Customer.Name);
        Assert.Equal("Debrecen", result.Customer.Address);
        Assert.Equal("janos@test.hu", result.Customer.Email);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingCustomer_ThrowsKeyNotFoundException()
    {
        var id = Guid.NewGuid();
        _customerRepository.GetByIdAsync(id).Returns((Customer?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.GetByIdAsync(id));
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_TrimsFieldsAndReturnsCreatedId()
    {
        var createdId = Guid.NewGuid();
        var request = new CreateCustomerRequest
        {
            Name = "  Kovács János  ",
            Address = "  Debrecen, Fő utca 1.  ",
            Email = "  janos@test.hu  "
        };

        _customerRepository.AddAsync(Arg.Any<Customer>())
            .Returns(callInfo =>
            {
                var entity = callInfo.Arg<Customer>();
                entity.Id = createdId;
                return entity;
            });

        var result = await _sut.CreateAsync(request);

        Assert.Equal(createdId, result.Id);
        await _customerRepository.Received(1).AddAsync(Arg.Is<Customer>(c =>
            c.Name == "Kovács János" &&
            c.Address == "Debrecen, Fő utca 1." &&
            c.Email == "janos@test.hu"));
    }

    [Fact]
    public async Task UpdateAsync_ExistingCustomer_UpdatesAndTrimsFields()
    {
        var id = Guid.NewGuid();
        var existing = new Customer { Id = id, Name = "Régi Név", Address = "Régi Cím", Email = "regi@test.hu" };
        _customerRepository.GetByIdAsync(id).Returns(existing);

        var request = new UpdateCustomerRequest
        {
            Name = "  Új Név  ",
            Address = "  Új Cím  ",
            Email = "  uj@test.hu  "
        };

        await _sut.UpdateAsync(id, request);

        Assert.Equal("Új Név", existing.Name);
        Assert.Equal("Új Cím", existing.Address);
        Assert.Equal("uj@test.hu", existing.Email);
        await _customerRepository.Received(1).UpdateAsync(existing);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingCustomer_ThrowsKeyNotFoundException()
    {
        var id = Guid.NewGuid();
        _customerRepository.GetByIdAsync(id).Returns((Customer?)null);

        var request = new UpdateCustomerRequest { Name = "Név", Address = "Cím", Email = "a@b.hu" };

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.UpdateAsync(id, request));
        await _customerRepository.DidNotReceive().UpdateAsync(Arg.Any<Customer>());
    }

    [Fact]
    public async Task DeleteAsync_ExistingCustomer_CallsRepositoryDelete()
    {
        var id = Guid.NewGuid();
        var existing = new Customer { Id = id, Name = "Kovács János", Address = "Debrecen", Email = "janos@test.hu" };
        _customerRepository.GetByIdAsync(id).Returns(existing);

        await _sut.DeleteAsync(id);

        await _customerRepository.Received(1).DeleteAsync(existing);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingCustomer_ThrowsKeyNotFoundException()
    {
        var id = Guid.NewGuid();
        _customerRepository.GetByIdAsync(id).Returns((Customer?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.DeleteAsync(id));
        await _customerRepository.DidNotReceive().DeleteAsync(Arg.Any<Customer>());
    }
}