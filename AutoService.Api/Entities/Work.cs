using AutoService.Contracts.Enums;

namespace AutoService.Api.Entities;

public class Work
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public string LicensePlate { get; set; } = string.Empty;

    public int ManufactureYear { get; set; }

    public WorkCategory Category { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Severity { get; set; }

    public string? RepairLog { get; set; }

    public WorkStatus Status { get; set; } = WorkStatus.Recorded;
}