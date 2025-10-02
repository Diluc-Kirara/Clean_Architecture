using Project.Application.Dtos;
using Project.Application.Interfaces;
using Project.Domain.Entities;

namespace Project.Application.Services;

public class ProductService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProductService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<ProjectGetDto?> GetByIdAsync(long id)
    {
        var entity = await _projectRepository.SelectByIdAsync(id);
        if (entity == null) return null;

        return new ProjectGetDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            Budget = entity.Budget,
            Manager = entity.Manager,
            Status = entity.Status,
            Priority = entity.Priority,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<List<ProjectGetDto>> GetAllAsync()
    {
        var entities = await _projectRepository.SelectAllAsync();
        return entities.Select(e => new ProjectGetDto
        {
            Id = e.Id,
            Name = e.Name,
            Description = e.Description,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            Budget = e.Budget,
            Manager = e.Manager,
            Status = e.Status,
            Priority = e.Priority,
            CreatedAt = e.CreatedAt
        }).ToList();
    }

    public async Task<List<ProjectGetDto>> GetAllPagedAsync(ProjectFilterParams filterParams)
    {
        var entities = await _projectRepository.SelectAllPagedAsync(filterParams.Skip, filterParams.Take);

        return entities.Select(e => new ProjectGetDto
        {
            Id = e.Id,
            Name = e.Name,
            Description = e.Description,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            Budget = e.Budget,
            Manager = e.Manager,
            Status = e.Status,
            Priority = e.Priority,
            CreatedAt = e.CreatedAt
        }).ToList();
    }

    public async Task AddAsync(ProjectCreateDto dto)
    {
        var entity = new ProjectMenegment
        {
            Name = dto.Name,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Budget = dto.Budget,
            Manager = dto.Manager,
            Status = dto.Status,
            Priority = dto.Priority,
            CreatedAt = DateTime.UtcNow
        };

        await _projectRepository.InsertAsync(entity);
    }

    public async Task UpdateAsync(long id, ProjectUpdateDto dto)
    {
        var entity = await _projectRepository.SelectByIdAsync(id);
        if (entity == null)
            throw new KeyNotFoundException($"Project with Id={id} not found");

        entity.Name = dto.Name;
        entity.Description = dto.Description;
        entity.StartDate = dto.StartDate;
        entity.EndDate = dto.EndDate;
        entity.Budget = dto.Budget;
        entity.Manager = dto.Manager;
        entity.Status = dto.Status;
        entity.Priority = dto.Priority;

        await _projectRepository.UpdateAsync(entity);
    }




    public async Task RemoveAsync(long id)
    {
        var entity = await _projectRepository.SelectByIdAsync(id);
        if (entity == null) throw new Exception("Project not found");

        await _projectRepository.RemoveAsync(entity);
    }
}
