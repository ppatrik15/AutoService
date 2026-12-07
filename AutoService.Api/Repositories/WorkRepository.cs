using AutoService.Api.Data;
using AutoService.Api.Entities;
using AutoService.Contracts.Enums;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Api.Repositories;

public class WorkRepository : IWorkRepository
{
    private readonly AppDbContext _dbContext;

    public WorkRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Work>> GetAllAsync()
    {
        return await _dbContext.Works
            .Include(w => w.Customer)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Work?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Works
            .Include(w => w.Customer)
            .FirstOrDefaultAsync(w => w.Id == id);
    }

    public async Task<int> CountActiveWorksAsync()
    {
        return await _dbContext.Works
            .CountAsync(w => w.Status != WorkStatus.Completed);
    }

    public async Task<Work> AddAsync(Work work)
    {
        _dbContext.Works.Add(work);
        await _dbContext.SaveChangesAsync();
        return work;
    }

    public async Task UpdateAsync(Work work)
    {
        _dbContext.Works.Update(work);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Work work)
    {
        _dbContext.Works.Remove(work);
        await _dbContext.SaveChangesAsync();
    }
}