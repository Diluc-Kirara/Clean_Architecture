using CommentSystem.Domain.Entities;

namespace CommentSystem.Application.Interfaces;

public interface ICommentRepository
{
    Task<Comment?> SelectByIdAsync(long id);
    Task<List<Comment>> SelectAllAsync();
    Task<List<Comment>> SelectAllPagedAsync(int skip, int take);
    Task InsertAsync(Comment comment);
    Task UpdateAsync(Comment comment);
    Task RemoveAsync(Comment comment);
}
