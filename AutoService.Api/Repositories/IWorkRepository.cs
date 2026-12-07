using AutoService.Api.Entities;

namespace AutoService.Api.Repositories;

public interface IWorkRepository
{
    Task<List<Work>> GetAllAsync();
    Task<Work?> GetByIdAsync(Guid id);
    Task<int> CountActiveWorksAsync();
    Task<Work> AddAsync(Work work);
    Task UpdateAsync(Work work);
    Task DeleteAsync(Work work);
}