using BlogPost.Application.Dtos;

namespace BlogPost.Application.Service;

public interface IBlogPostService
{
    Task<BlogPostGetDto?> GetByIdAsync(long id);
    Task<List<BlogPostGetDto>> GetAllAsync();
    Task<List<BlogPostGetDto>> GetAllPagedAsync(BlogPostFilterParams filterParams);
    Task AddAsync(BlogPostCreateDto dto);
    Task UpdateAsync(long id, BlogPostUpdateDto dto);
    Task RemoveAsync(long id);
}
