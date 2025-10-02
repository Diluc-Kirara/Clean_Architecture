using CommentSystem.Application.Interfaces;
using CommentSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CommentSystem.Infrastructure.Persistence.Repository;

public class CommentRepository : ICommentRepository
{
    private readonly AppDbContext _context;

    public CommentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Comment?> SelectByIdAsync(long id)
    {
        return await _context.Comments.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<List<Comment>> SelectAllAsync()
    {
        return await _context.Comments.ToListAsync();
    }

    public async Task<List<Comment>> SelectAllPagedAsync(int skip, int take)
    {
        return await _context.Comments.Skip(skip).Take(take).ToListAsync();
    }

    public async Task InsertAsync(Comment comment)
    {
        await _context.Comments.AddAsync(comment);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Comment comment)
    {
        _context.Comments.Update(comment);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(Comment comment)
    {
        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();
    }
}
