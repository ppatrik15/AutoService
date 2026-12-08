using AutoService.Api.Entities;
using AutoService.Api.Repositories;
using AutoService.Api.Services;
using AutoService.Contracts.Enums;
using AutoService.Contracts.Works;
using NSubstitute;

namespace AutoService.Tests.Services;

public class WorkServiceTests
{
    private readonly IWorkRepository _workRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IWorkHourEstimator _workHourEstimator;
    private readonly WorkService _sut;

    public WorkServiceTests()
    {
        _workRepository = Substitute.For<IWorkRepository>();
        _customerRepository = Substitute.For<ICustomerRepository>();
        _workHourEstimator = Substitute.For<IWorkHourEstimator>();

        _sut = new WorkService(_workRepository, _customerRepository, _workHourEstimator);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedWorksWithEstimatedHours()
    {
        var customer = new Customer { Id = Guid.NewGuid(), Name = "Kovács János", Address = "Debrecen", Email = "j@test.hu" };
        var works = new List<Work>
        {
            new()
            {
                Id = Guid.NewGuid(),
                CustomerId = customer.Id,
                Customer = customer,
                LicensePlate = "ABC-123",
                ManufactureYear = 2018,
                Category = WorkCategory.Engine,
                Description = "Motorhiba",
                Severity = 7,
                Status = WorkStatus.Recorded
            }
        };

        _workRepository.GetAllAsync().Returns(works);
        _workRepository.CountActiveWorksAsync().Returns(3);
        _workHourEstimator.Estimate(WorkCategory.Engine, 2018, 7, 3).Returns(5.76);

        var result = await _sut.GetAllAsync();

        Assert.Single(result.Works);
        Assert.Equal("Kovács János", result.Works[0].CustomerName);
        Assert.Equal(5.76, result.Works[0].EstimatedHours);
        _workHourEstimator.Received(1).Estimate(WorkCategory.Engine, 2018, 7, 3);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingWork_ReturnsMappedDtoWithEstimatedHours()
    {
        var id = Guid.NewGuid();
        var customer = new Customer { Id = Guid.NewGuid(), Name = "Nagy Anna", Address = "Budapest", Email = "a@test.hu" };
        var work = new Work
        {
            Id = id,
            CustomerId = customer.Id,
            Customer = customer,
            LicensePlate = "XYZ-987",
            ManufactureYear = 2020,
            Category = WorkCategory.Brakes,
            Description = "Fékbetét csere",
            Severity = 5,
            Status = WorkStatus.InProgress
        };

        _workRepository.GetByIdAsync(id).Returns(work);
        _workRepository.CountActiveWorksAsync().Returns(2);
        _workHourEstimator.Estimate(WorkCategory.Brakes, 2020, 5, 2).Returns(2.4);

        var result = await _sut.GetByIdAsync(id);

        Assert.Equal(id, result.Work.Id);
        Assert.Equal("Nagy Anna", result.Work.CustomerName);
        Assert.Equal(2.4, result.Work.EstimatedHours);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingWork_ThrowsKeyNotFoundException()
    {
        var id = Guid.NewGuid();
        _workRepository.GetByIdAsync(id).Returns((Work?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.GetByIdAsync(id));
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_NormalizesFieldsSetsRecordedStatusAndReturnsId()
    {
        var customerId = Guid.NewGuid();
        var createdId = Guid.NewGuid();
        _customerRepository.ExistsAsync(customerId).Returns(true);

        _workRepository.AddAsync(Arg.Any<Work>())
            .Returns(callInfo =>
            {
                var entity = callInfo.Arg<Work>();
                entity.Id = createdId;
                return entity;
            });

        var request = new CreateWorkRequest
        {
            CustomerId = customerId,
            LicensePlate = "  abc-123  ",
            ManufactureYear = 2019,
            Category = WorkCategory.Suspension,
            Description = "  Futómű kopog  ",
            Severity = 6
        };

        var result = await _sut.CreateAsync(request);

        Assert.Equal(createdId, result.Id);
        await _workRepository.Received(1).AddAsync(Arg.Is<Work>(w =>
            w.CustomerId == customerId &&
            w.LicensePlate == "ABC-123" &&
            w.Description == "Futómű kopog" &&
            w.Status == WorkStatus.Recorded));
    }

    [Fact]
    public async Task CreateAsync_NonExistingCustomer_ThrowsKeyNotFoundException()
    {
        var customerId = Guid.NewGuid();
        _customerRepository.ExistsAsync(customerId).Returns(false);

        var request = new CreateWorkRequest
        {
            CustomerId = customerId,
            LicensePlate = "ABC-123",
            ManufactureYear = 2019,
            Category = WorkCategory.Brakes,
            Description = "Fékhiba",
            Severity = 4
        };

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.CreateAsync(request));
        await _workRepository.DidNotReceive().AddAsync(Arg.Any<Work>());
    }

    [Theory]
    [InlineData(WorkStatus.Recorded, WorkStatus.Recorded)]
    [InlineData(WorkStatus.Recorded, WorkStatus.InProgress)]
    [InlineData(WorkStatus.InProgress, WorkStatus.InProgress)]
    [InlineData(WorkStatus.InProgress, WorkStatus.Completed)]
    [InlineData(WorkStatus.Completed, WorkStatus.Completed)]
    public async Task UpdateAsync_ValidStatusTransition_UpdatesWork(WorkStatus currentStatus, WorkStatus newStatus)
    {
        var id = Guid.NewGuid();
        var existing = new Work
        {
            Id = id,
            LicensePlate = "ABC-123",
            ManufactureYear = 2018,
            Category = WorkCategory.Bodywork,
            Description = "Régi leírás",
            Severity = 3,
            Status = currentStatus
        };
        _workRepository.GetByIdAsync(id).Returns(existing);

        var request = new UpdateWorkRequest
        {
            LicensePlate = "  def-456 ",
            ManufactureYear = 2019,
            Category = WorkCategory.Brakes,
            Description = "  Új leírás  ",
            Severity = 5,
            Status = newStatus,
            RepairLog = newStatus == WorkStatus.Completed ? "  Fékbetét kicserélve  " : null
        };

        await _sut.UpdateAsync(id, request);

        Assert.Equal("DEF-456", existing.LicensePlate);
        Assert.Equal("Új leírás", existing.Description);
        Assert.Equal(newStatus, existing.Status);
        await _workRepository.Received(1).UpdateAsync(existing);
    }

    [Theory]
    [InlineData(WorkStatus.Recorded, WorkStatus.Completed)]   // Átugrás tiltva
    [InlineData(WorkStatus.InProgress, WorkStatus.Recorded)]  // Visszalépés tiltva
    [InlineData(WorkStatus.Completed, WorkStatus.InProgress)] // Visszalépés tiltva
    [InlineData(WorkStatus.Completed, WorkStatus.Recorded)]   // Visszalépés tiltva
    public async Task UpdateAsync_InvalidStatusTransition_ThrowsInvalidOperationException(
        WorkStatus currentStatus, WorkStatus newStatus)
    {
        var id = Guid.NewGuid();
        var existing = new Work { Id = id, Status = currentStatus };
        _workRepository.GetByIdAsync(id).Returns(existing);

        var request = new UpdateWorkRequest
        {
            LicensePlate = "ABC-123",
            ManufactureYear = 2018,
            Category = WorkCategory.Brakes,
            Description = "Leírás",
            Severity = 5,
            Status = newStatus,
            RepairLog = "Javítva"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.UpdateAsync(id, request));
        await _workRepository.DidNotReceive().UpdateAsync(Arg.Any<Work>());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task UpdateAsync_CompletedWithoutRepairLog_ThrowsInvalidOperationException(string? emptyRepairLog)
    {
        var id = Guid.NewGuid();
        var existing = new Work { Id = id, Status = WorkStatus.InProgress };
        _workRepository.GetByIdAsync(id).Returns(existing);

        var request = new UpdateWorkRequest
        {
            LicensePlate = "ABC-123",
            ManufactureYear = 2018,
            Category = WorkCategory.Brakes,
            Description = "Leírás",
            Severity = 5,
            Status = WorkStatus.Completed,
            RepairLog = emptyRepairLog
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.UpdateAsync(id, request));
        await _workRepository.DidNotReceive().UpdateAsync(Arg.Any<Work>());
    }

    [Fact]
    public async Task UpdateAsync_NonExistingWork_ThrowsKeyNotFoundException()
    {
        var id = Guid.NewGuid();
        _workRepository.GetByIdAsync(id).Returns((Work?)null);

        var request = new UpdateWorkRequest
        {
            LicensePlate = "ABC-123",
            ManufactureYear = 2018,
            Category = WorkCategory.Brakes,
            Description = "Leírás",
            Severity = 5,
            Status = WorkStatus.Recorded
        };

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.UpdateAsync(id, request));
        await _workRepository.DidNotReceive().UpdateAsync(Arg.Any<Work>());
    }

    [Fact]
    public async Task DeleteAsync_ExistingWork_CallsRepositoryDelete()
    {
        var id = Guid.NewGuid();
        var existing = new Work { Id = id };
        _workRepository.GetByIdAsync(id).Returns(existing);

        await _sut.DeleteAsync(id);

        await _workRepository.Received(1).DeleteAsync(existing);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingWork_ThrowsKeyNotFoundException()
    {
        var id = Guid.NewGuid();
        _workRepository.GetByIdAsync(id).Returns((Work?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.DeleteAsync(id));
        await _workRepository.DidNotReceive().DeleteAsync(Arg.Any<Work>());
    }
}