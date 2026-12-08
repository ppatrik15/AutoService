using AutoService.Contracts.Enums;

namespace AutoService.Api.Services;

public interface IWorkHourEstimator
{
    double Estimate(WorkCategory category, int manufactureYear, int severity, int activeWorkCount);
}