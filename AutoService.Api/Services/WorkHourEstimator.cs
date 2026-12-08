using AutoService.Contracts.Enums;

namespace AutoService.Api.Services;

public class WorkHourEstimator : IWorkHourEstimator
{
    private readonly TimeProvider _timeProvider;

    public WorkHourEstimator(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public double Estimate(WorkCategory category, int manufactureYear, int severity, int activeWorkCount)
    {
        double categoryHours = GetCategoryBaseHours(category);
        double ageMultiplier = GetAgeMultiplier(manufactureYear);
        double severityMultiplier = GetSeverityMultiplier(severity);
        double workloadMultiplier = GetWorkloadMultiplier(activeWorkCount);

        double result = categoryHours * ageMultiplier * severityMultiplier * workloadMultiplier;

        return Math.Round(result, 2, MidpointRounding.AwayFromZero);
    }

    private static double GetCategoryBaseHours(WorkCategory category) => category switch
    {
        WorkCategory.Bodywork => 3.0,
        WorkCategory.Engine => 8.0,
        WorkCategory.Suspension => 6.0,
        WorkCategory.Brakes => 4.0,
        _ => throw new ArgumentOutOfRangeException(nameof(category), category, "The given work category does not exist")
    };

    private double GetAgeMultiplier(int manufactureYear)
    {
        int currentYear = _timeProvider.GetUtcNow().Year;
        int age = Math.Max(0, currentYear - manufactureYear);

        return age switch
        {
            <= 5 => 0.5,
            <= 10 => 1.0,
            <= 20 => 1.5,
            _ => 2.0
        };
    }

    private static double GetSeverityMultiplier(int severity) => severity switch
    {
        >= 1 and <= 2 => 0.2,
        >= 3 and <= 4 => 0.4,
        >= 5 and <= 7 => 0.6,
        >= 8 and <= 9 => 0.8,
        10 => 1.0,
        _ => throw new ArgumentOutOfRangeException(nameof(severity), severity, "The severity must be between 1 and 10")
    };

    private static double GetWorkloadMultiplier(int activeWorkCount) => activeWorkCount switch
    {
        < 0 => throw new ArgumentOutOfRangeException(nameof(activeWorkCount), activeWorkCount, "The number of active works cannot be negative"),
        <= 2 => 1.0,
        <= 5 => 1.2,
        <= 7 => 1.4,
        _ => 2.0
    };
}