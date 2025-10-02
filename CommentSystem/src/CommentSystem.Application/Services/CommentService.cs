using CommentSystem.Application.Dtos;
using CommentSystem.Application.Interfaces;
using CommentSystem.Domain.Entities;

namespace CommentSystem.Application.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _repository;

    public CommentService(ICommentRepository repository)
    {
        _repository = repository;
    }

    public async Task<CommentGetDto?> GetByIdAsync(long id)
    {
        var comment = await _repository.SelectByIdAsync(id);
        return comment == null ? null : MapToGetDto(comment);
    }

    public async Task<List<CommentGetDto>> GetAllAsync()
    {
        var comments = await _repository.SelectAllAsync();
        return comments.Select(MapToGetDto).ToList();
    }

    public async Task<List<CommentGetDto>> GetAllPagedAsync(CommentFilterParams filterParams)
    {
        var posts = await _repository.SelectAllPagedAsync(filterParams.Skip, filterParams.Take);
        return posts.Select(c => new CommentGetDto
        {
            Id = c.Id,
            PostId = c.PostId,
            Author = c.Author,
            Content = c.Content,
            Email = c.Email,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt,
            Likes = c.Likes,
            Dislikes = c.Dislikes,
            Status = c.Status
        }).ToList();
    }

    public async Task AddAsync(CommentCreateDto dto)
    {
        var comment = new Comment
        {
            PostId = dto.PostId,
            Author = dto.Author,
            Content = dto.Content,
            Email = dto.Email,
            CreatedAt = DateTime.UtcNow,
            Status = "Active"
        };

        await _repository.InsertAsync(comment);
    }

    public async Task UpdateAsync(long id, CommentUpdateDto dto)
    {
        var comment = await _repository.SelectByIdAsync(id);
        if (comment == null) return;

        comment.Content = dto.Content;
        comment.Likes = dto.Likes;
        comment.Dislikes = dto.Dislikes;
        comment.Status = dto.Status;
        comment.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(comment);
    }

    public async Task RemoveAsync(long id)
    {
        var comment = await _repository.SelectByIdAsync(id);
        if (comment != null)
        {
            await _repository.RemoveAsync(comment);
        }
    }

    private CommentGetDto MapToGetDto(Comment c)
    {
        return new CommentGetDto
        {
            Id = c.Id,
            PostId = c.PostId,
            Author = c.Author,
            Content = c.Content,
            Email = c.Email,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt,
            Likes = c.Likes,
            Dislikes = c.Dislikes,
            Status = c.Status
        };
    }
}
