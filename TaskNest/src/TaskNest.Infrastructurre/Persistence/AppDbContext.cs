using Microsoft.EntityFrameworkCore;
using Tasknest.Domain.Entities;
using TaskNest.Infrastructurre.Persistence.Configurations;

namespace TaskNest.Infrastructurre.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<TaskMenegment> TaskMenegments { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new TaskConfiguration());
    }
}
