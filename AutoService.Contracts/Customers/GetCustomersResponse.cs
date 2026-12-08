namespace AutoService.Contracts.Customers;

public class GetCustomersResponse
{
    public List<CustomerDto> Customers { get; set; } = [];
}