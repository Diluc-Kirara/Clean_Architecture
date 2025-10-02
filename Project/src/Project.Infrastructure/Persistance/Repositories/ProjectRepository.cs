using Microsoft.EntityFrameworkCore;
using Project.Application.Interfaces;
using Project.Domain.Entities;

namespace Project.Infrastructure.Persistance.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _appDbContext;

    public ProjectRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<ProjectMenegment>> SelectAllAsync()
    {
        return await _appDbContext.ProjectMenegment.ToListAsync();
    }
    public async Task<List<ProjectMenegment>> SelectAllPagedAsync(int skip, int take)
    {
        return await _appDbContext.ProjectMenegment
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task<ProjectMenegment?> SelectByIdAsync(long id)
    {
        return await _appDbContext.ProjectMenegment
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task InsertAsync(ProjectMenegment projectmenegment)
    {
        await _appDbContext.ProjectMenegment.AddAsync(projectmenegment);
        await _appDbContext.SaveChangesAsync();
    }


    public async Task UpdateAsync(ProjectMenegment projectmenegment)
    {
        _appDbContext.ProjectMenegment.Update(projectmenegment);
        await _appDbContext.SaveChangesAsync();
    }

    public async Task RemoveAsync(ProjectMenegment projectmenegment)
    {
        _appDbContext.ProjectMenegment.Remove(projectmenegment);
        await _appDbContext.SaveChangesAsync();
    }
}
