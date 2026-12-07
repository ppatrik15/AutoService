using AutoService.Contracts.Enums;

namespace AutoService.Contracts.Works;

public class WorkDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; }
    public string LicensePlate { get; set; }
    public int ManufacturerYear { get; set; }
    public WorkCategory Category { get; set; }
    public string Description { get; set; }
    public int severity { get; set; }
    public string? RepairLog { get; set; }
    public WorkStatus Status { get; set; }
    public double EstimatedHours { get; set; }
}