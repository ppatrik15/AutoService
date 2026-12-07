using System.ComponentModel.DataAnnotations;
using AutoService.Contracts.Enums;

namespace AutoService.Contracts.Works;

public class CreateWorkRequest
{
    [Required]
    public Guid CustomerId { get; set; }
    
    [Required(ErrorMessage = "License plate number is required")]
    [RegularExpression(@"^[A-Z]{3}-\d{3}$", ErrorMessage = "Invalid format")]
    public string LicensePlate { get; set; }
    
    [Range(1900, 2100, ErrorMessage = "The manifacture year must be between 1900 and 20100")]
    public int ManifactureYear { get; set; }
    
    [EnumDataType(typeof(WorkCategory))]
    public WorkCategory Category { get; set; }

    [Required(ErrorMessage = "Description cannot be empty")]
    public string Description { get; set; } = string.Empty;
    
    [Range(1,10, ErrorMessage = "The severity must be between 1 and 10")]
    public int severity { get; set; }
    
    public string? RepairLog { get; set; }
    public WorkStatus Status { get; set; } = WorkStatus.Recorded;
}