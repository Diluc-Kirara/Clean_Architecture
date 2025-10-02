using Project.Domain.Entities;

namespace Project.Application.Interfaces;

public interface IProjectRepository
{
    Task<ProjectMenegment?> SelectByIdAsync(long id);
    Task<List<ProjectMenegment>> SelectAllAsync();
    Task<List<ProjectMenegment>> SelectAllPagedAsync(int skip, int take);
    Task InsertAsync(ProjectMenegment projectmenegment);
    Task UpdateAsync(ProjectMenegment projectmenegment);
    Task RemoveAsync(ProjectMenegment projectmenegment);
}
