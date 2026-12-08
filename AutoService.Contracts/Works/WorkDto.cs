using AutoService.Contracts.Enums;

namespace AutoService.Contracts.Works;

public class WorkDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public int ManufactureYear { get; set; }
    public WorkCategory Category { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Severity { get; set; }
    public string? RepairLog { get; set; }
    public WorkStatus Status { get; set; }
    public double EstimatedHours { get; set; }
}