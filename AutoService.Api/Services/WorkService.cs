using AutoService.Api.Entities;
using AutoService.Api.Repositories;
using AutoService.Contracts.Enums;
using AutoService.Contracts.Works;

namespace AutoService.Api.Services;

public class WorkService : IWorkService
{
    private readonly IWorkRepository _workRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IWorkHourEstimator _workHourEstimator;

    public WorkService(
        IWorkRepository workRepository,
        ICustomerRepository customerRepository,
        IWorkHourEstimator workHourEstimator)
    {
        _workRepository = workRepository;
        _customerRepository = customerRepository;
        _workHourEstimator = workHourEstimator;
    }

    public async Task<GetWorksResponse> GetAllAsync()
    {
        var works = await _workRepository.GetAllAsync();
        var activeWorkCount = await _workRepository.CountActiveWorksAsync();

        return new GetWorksResponse
        {
            Works = works.Select(w => MapToDto(w, activeWorkCount)).ToList()
        };
    }

    public async Task<GetWorkResponse> GetByIdAsync(Guid id)
    {
        var work = await _workRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Work cannot be found (ID: {id}).");

        var activeWorkCount = await _workRepository.CountActiveWorksAsync();

        return new GetWorkResponse
        {
            Work = MapToDto(work, activeWorkCount)
        };
    }

    public async Task<CreateWorkResponse> CreateAsync(CreateWorkRequest request)
    {
        var customerExists = await _customerRepository.ExistsAsync(request.CustomerId);
        if (!customerExists)
        {
            throw new KeyNotFoundException($"Customer cannot be found (ID: {request.CustomerId}).");
        }

        var work = new Work
        {
            CustomerId = request.CustomerId,
            LicensePlate = request.LicensePlate.Trim().ToUpperInvariant(),
            ManufactureYear = request.ManufactureYear,
            Category = request.Category,
            Description = request.Description.Trim(),
            Severity = request.Severity,
            Status = WorkStatus.Recorded
        };

        var created = await _workRepository.AddAsync(work);

        return new CreateWorkResponse
        {
            Id = created.Id
        };
    }

    public async Task UpdateAsync(Guid id, UpdateWorkRequest request)
    {
        var work = await _workRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"A megadott munka nem található (ID: {id}).");

        ValidateStatusTransition(work.Status, request.Status);

        if (request.Status == WorkStatus.Completed && string.IsNullOrWhiteSpace(request.RepairLog))
        {
            throw new InvalidOperationException("Befejezett státusz esetén a javítási napló kitöltése kötelező.");
        }

        work.LicensePlate = request.LicensePlate.Trim().ToUpperInvariant();
        work.ManufactureYear = request.ManufactureYear;
        work.Category = request.Category;
        work.Description = request.Description.Trim();
        work.Severity = request.Severity;
        work.RepairLog = string.IsNullOrWhiteSpace(request.RepairLog) ? null : request.RepairLog.Trim();
        work.Status = request.Status;

        await _workRepository.UpdateAsync(work);
    }

    public async Task DeleteAsync(Guid id)
    {
        var work = await _workRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"A megadott munka nem található (ID: {id}).");

        await _workRepository.DeleteAsync(work);
    }

    private static void ValidateStatusTransition(WorkStatus currentStatus, WorkStatus newStatus)
    {
        if (currentStatus == newStatus)
        {
            return;
        }

        var isValid = (currentStatus, newStatus) switch
        {
            (WorkStatus.Recorded, WorkStatus.InProgress) => true,
            (WorkStatus.InProgress, WorkStatus.Completed) => true,
            _ => false
        };

        if (!isValid)
        {
            throw new InvalidOperationException(
                $"Érvénytelen státuszváltás: {currentStatus} -> {newStatus}. A munka csak sorrendben léphet előre.");
        }
    }

    private WorkDto MapToDto(Work work, int activeWorkCount) => new()
    {
        Id = work.Id,
        CustomerId = work.CustomerId,
        CustomerName = work.Customer?.Name ?? string.Empty,
        LicensePlate = work.LicensePlate,
        ManufactureYear = work.ManufactureYear,
        Category = work.Category,
        Description = work.Description,
        Severity = work.Severity,
        RepairLog = work.RepairLog,
        Status = work.Status,
        EstimatedHours = _workHourEstimator.Estimate(
            work.Category,
            work.ManufactureYear,
            work.Severity,
            activeWorkCount)
    };
}