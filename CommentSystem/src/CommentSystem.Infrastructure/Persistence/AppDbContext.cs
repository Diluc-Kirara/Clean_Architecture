using CommentSystem.Domain.Entities;
using CommentSystem.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CommentSystem.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Comment> Comments { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new CommentConfiguration());
    }
}
