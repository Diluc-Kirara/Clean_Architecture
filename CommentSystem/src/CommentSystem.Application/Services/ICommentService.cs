using CommentSystem.Application.Dtos;

namespace CommentSystem.Application.Services;

public interface ICommentService
{
    Task<CommentGetDto?> GetByIdAsync(long id);
    Task<List<CommentGetDto>> GetAllAsync();
    Task<List<CommentGetDto>> GetAllPagedAsync(CommentFilterParams filterParams);
    Task AddAsync(CommentCreateDto dto);
    Task UpdateAsync(long id, CommentUpdateDto dto);
    Task RemoveAsync(long id);
}