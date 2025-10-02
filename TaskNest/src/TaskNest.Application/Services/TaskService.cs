using Microsoft.VisualBasic;
using Tasknest.Domain.Entities;
using TaskNest.Application.Dtos;
using TaskNest.Application.Interfaces;

namespace TaskNest.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<TaskGetDto?> GetByIdAsync(long id)
    {
        var entity = await _taskRepository.SelectByIdAsync(id);
        if (entity == null) return null;

        return new TaskGetDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            AssignedTo = entity.AssignedTo,
            Status = entity.Status,
            Priority = entity.Priority,
            DueDate = entity.DueDate,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            Notes = entity.Notes,
        };
    }

    public async Task<List<TaskGetDto>> GetAllAsync()
    {
        var entities = await _taskRepository.SelectAllAsync();
        return entities.Select(e => new TaskGetDto
        {
            Id = e.Id,
            Title = e.Title,
            Description = e.Description,
            AssignedTo = e.AssignedTo,
            Status = e.Status,
            Priority = e.Priority,
            DueDate = e.DueDate,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            Notes = e.Notes,
        }).ToList();
    }

    public async Task<List<TaskGetDto>> GetAllPagedAsync(TaskFilterParams filterParams)
    {
        var entities = await _taskRepository.SelectAllPagedAsync(filterParams.Skip, filterParams.Take);

        return entities.Select(e => new TaskGetDto
        {
            Id = e.Id,
            Title = e.Title,
            Description = e.Description,
            AssignedTo = e.AssignedTo,
            Status = e.Status,
            Priority = e.Priority,
            DueDate = e.DueDate,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            Notes = e.Notes,
        }).ToList();
    }

    public async Task AddAsync(TaskCreateDto dto)
    {
        var entity = new TaskMenegment
        {
            Title = dto.Title,
            Description = dto.Description,
            AssignedTo = dto.AssignedTo,
            Status = dto.Status,
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            Notes = dto.Notes,
        };

        await _taskRepository.InsertAsync(entity);
    }

    public async Task UpdateAsync(long id, TaskUpdateDto dto)
    {
        var entity = await _taskRepository.SelectByIdAsync(id);
        if (entity == null)
            throw new KeyNotFoundException($"Project with Id={id} not found");

        entity.Title = dto.Title;
        entity.Description = dto.Description;
        entity.AssignedTo = dto.AssignedTo;
        entity.Status = dto.Status;
        entity.Priority = dto.Priority;
        entity.DueDate = dto.DueDate;
        entity.CreatedAt = dto.CreatedAt;
        entity.UpdatedAt = dto.UpdatedAt;
        entity.Notes = dto.Notes;

        await _taskRepository.UpdateAsync(entity);
    }




    public async Task RemoveAsync(long id)
    {
        var entity = await _taskRepository.SelectByIdAsync(id);
        if (entity == null) throw new Exception("Project not found");

        await _taskRepository.RemoveAsync(entity);
    }
}
