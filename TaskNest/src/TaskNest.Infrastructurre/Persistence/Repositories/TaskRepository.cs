using Microsoft.EntityFrameworkCore;
using Tasknest.Domain.Entities;
using TaskNest.Application.Interfaces;

namespace TaskNest.Infrastructurre.Persistence.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _appDbContext;
    public TaskRepository(AppDbContext appcontext)
    {
        _appDbContext = appcontext;
    }
    public async Task<List<TaskMenegment>> SelectAllAsync()
    {
        return await _appDbContext.TaskMenegments.ToListAsync();
    }
    public async Task<List<TaskMenegment>> SelectAllPagedAsync(int skip, int take)
    {
        return await _appDbContext.TaskMenegments
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task<TaskMenegment?> SelectByIdAsync(long id)
    {
        return await _appDbContext.TaskMenegments
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task InsertAsync(TaskMenegment projectmenegment)
    {
        await _appDbContext.TaskMenegments.AddAsync(projectmenegment);
        await _appDbContext.SaveChangesAsync();
    }


    public async Task UpdateAsync(TaskMenegment projectmenegment)
    {
        _appDbContext.TaskMenegments.Update(projectmenegment);
        await _appDbContext.SaveChangesAsync();
    }

    public async Task RemoveAsync(TaskMenegment projectmenegment)
    {
        _appDbContext.TaskMenegments.Remove(projectmenegment);
        await _appDbContext.SaveChangesAsync();
    }
}
