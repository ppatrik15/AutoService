namespace AutoService.Contracts.Customers;

public class GetCustomerResponse
{
    public CustomerDto Customer { get; set; } = new();
}