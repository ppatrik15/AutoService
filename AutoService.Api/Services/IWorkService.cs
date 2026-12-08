using AutoService.Contracts.Works;

namespace AutoService.Api.Services;

public interface IWorkService
{
    Task<GetWorksResponse> GetAllAsync();
    Task<GetWorkResponse> GetByIdAsync(Guid id);
    Task<CreateWorkResponse> CreateAsync(CreateWorkRequest request);
    Task UpdateAsync(Guid id, UpdateWorkRequest request);
    Task DeleteAsync(Guid id);
}