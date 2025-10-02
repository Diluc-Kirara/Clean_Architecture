using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using TaskNest.Infrastructurre.Persistence;

namespace TaskNest.Infrastructurre;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        // Укажи строку подключения к своей базе
        optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=SkillSystemDb;User Id=sa;Password=1971tm3009;TrustServerCertificate=True;");

        return new AppDbContext(optionsBuilder.Options);
    }
}