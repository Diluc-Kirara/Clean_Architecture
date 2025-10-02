using Tasknest.Domain.Entities;

namespace TaskNest.Application.Interfaces;

public interface ITaskRepository
{
    Task<TaskMenegment?> SelectByIdAsync(long id);
    Task<List<TaskMenegment>> SelectAllAsync();
    Task<List<TaskMenegment>> SelectAllPagedAsync(int skip, int take);
    Task InsertAsync(TaskMenegment taskmenegment);
    Task UpdateAsync(TaskMenegment taskmenegment);
    Task RemoveAsync(TaskMenegment taskmenegment);
}
