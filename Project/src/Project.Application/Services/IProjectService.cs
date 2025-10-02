using Project.Application.Dtos;

namespace Project.Application.Services;

public interface IProjectService
{
    Task<ProjectGetDto?> GetByIdAsync(long id);
    Task<List<ProjectGetDto>> GetAllAsync();
    Task<List<ProjectGetDto>> GetAllPagedAsync(ProjectFilterParams filterParams);
    Task AddAsync(ProjectCreateDto dto);
    Task UpdateAsync(long id, ProjectUpdateDto dto);
    Task RemoveAsync(long id);
}
