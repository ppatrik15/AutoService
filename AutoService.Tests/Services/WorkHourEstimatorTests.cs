using AutoService.Api.Services;
using AutoService.Contracts.Enums;
using AutoService.Tests.Helpers;

namespace AutoService.Tests.Services;

public class WorkHourEstimatorTests
{
    private readonly WorkHourEstimator _sut;

    public WorkHourEstimatorTests()
    {
        var fakeTime = new FakeTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
        _sut = new WorkHourEstimator(fakeTime);
    }

    [Theory]
    [InlineData(WorkCategory.Bodywork, 3.0)]
    [InlineData(WorkCategory.Engine, 8.0)]
    [InlineData(WorkCategory.Suspension, 6.0)]
    [InlineData(WorkCategory.Brakes, 4.0)]
    public void Estimate_Categories_ReturnsExpectedBaseHours(WorkCategory category, double expectedHours)
    {
        // Age: 6 (1.0), Severity: 10 (1.0), ActiveWorks: 0 (1.0)
        var result = _sut.Estimate(category, manufactureYear: 2020, severity: 10, activeWorkCount: 0);

        Assert.Equal(expectedHours, result);
    }

    [Theory]
    [InlineData(2027, 4.0)]  // Jövőbeli év -> 0 éves (0.5)
    [InlineData(2026, 4.0)]  // 0 éves (0.5)
    [InlineData(2021, 4.0)]  // 5 éves (0.5)
    [InlineData(2020, 8.0)]  // 6 éves (1.0)
    [InlineData(2016, 8.0)]  // 10 éves (1.0)
    [InlineData(2015, 12.0)] // 11 éves (1.5)
    [InlineData(2006, 12.0)] // 20 éves (1.5)
    [InlineData(2005, 16.0)] // 21 éves (2.0)
    public void Estimate_AgeBoundaries_ReturnsExpectedHours(int manufactureYear, double expectedHours)
    {
        // Engine: 8.0, Severity: 10 (1.0), ActiveWorks: 0 (1.0)
        var result = _sut.Estimate(WorkCategory.Engine, manufactureYear, severity: 10, activeWorkCount: 0);

        Assert.Equal(expectedHours, result);
    }

    [Theory]
    [InlineData(1, 1.6)]  // 0.2
    [InlineData(2, 1.6)]  // 0.2
    [InlineData(3, 3.2)]  // 0.4
    [InlineData(4, 3.2)]  // 0.4
    [InlineData(5, 4.8)]  // 0.6
    [InlineData(7, 4.8)]  // 0.6
    [InlineData(8, 6.4)]  // 0.8
    [InlineData(9, 6.4)]  // 0.8
    [InlineData(10, 8.0)] // 1.0
    public void Estimate_SeverityBoundaries_ReturnsExpectedHours(int severity, double expectedHours)
    {
        // Engine: 8.0, Age: 6 (1.0), ActiveWorks: 0 (1.0)
        var result = _sut.Estimate(WorkCategory.Engine, manufactureYear: 2020, severity, activeWorkCount: 0);

        Assert.Equal(expectedHours, result);
    }

    [Theory]
    [InlineData(0, 8.0)]   // 1.0
    [InlineData(2, 8.0)]   // 1.0
    [InlineData(3, 9.6)]   // 1.2
    [InlineData(5, 9.6)]   // 1.2
    [InlineData(6, 11.2)]  // 1.4
    [InlineData(7, 11.2)]  // 1.4
    [InlineData(8, 16.0)]  // 2.0
    [InlineData(15, 16.0)] // 2.0
    public void Estimate_WorkloadBoundaries_ReturnsExpectedHours(int activeWorkCount, double expectedHours)
    {
        // Engine: 8.0, Age: 6 (1.0), Severity: 10 (1.0)
        var result = _sut.Estimate(WorkCategory.Engine, manufactureYear: 2020, severity: 10, activeWorkCount);

        Assert.Equal(expectedHours, result);
    }

    [Fact]
    public void Estimate_CombinedFactors_ReturnsRoundedResult()
    {
        // Bodywork (3.0) * 15 éves (1.5) * Severity 6 (0.6) * ActiveWorks 4 (1.2) = 3.24
        var result = _sut.Estimate(WorkCategory.Bodywork, manufactureYear: 2011, severity: 6, activeWorkCount: 4);

        Assert.Equal(3.24, result);
    }

    [Fact]
    public void Estimate_InvalidCategory_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _sut.Estimate((WorkCategory)999, manufactureYear: 2020, severity: 5, activeWorkCount: 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(11)]
    public void Estimate_InvalidSeverity_ThrowsArgumentOutOfRangeException(int invalidSeverity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _sut.Estimate(WorkCategory.Brakes, manufactureYear: 2020, invalidSeverity, activeWorkCount: 1));
    }

    [Fact]
    public void Estimate_NegativeActiveWorkCount_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _sut.Estimate(WorkCategory.Brakes, manufactureYear: 2020, severity: 5, activeWorkCount: -1));
    }
}