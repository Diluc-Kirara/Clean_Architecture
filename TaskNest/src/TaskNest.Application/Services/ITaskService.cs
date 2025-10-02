
using TaskNest.Application.Dtos;

namespace TaskNest.Application.Services;

public interface ITaskService
{
    Task<TaskGetDto?> GetByIdAsync(long id);
    Task<List<TaskGetDto>> GetAllAsync();
    Task<List<TaskGetDto>> GetAllPagedAsync(TaskFilterParams filterParams);
    Task AddAsync(TaskCreateDto dto);
    Task UpdateAsync(long id, TaskUpdateDto dto);
    Task RemoveAsync(long id);
}
