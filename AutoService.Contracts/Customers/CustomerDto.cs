namespace AutoService.Contracts.Customers;

public class CustomerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Address  { get; set; }
}