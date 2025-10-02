using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using TicketSystem.Infrastructure.Persistence;

namespace TicketSystem.Infrastructure;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=SkillSystemDb;User Id=sa;Password=1971tm3009;TrustServerCertificate=True;");

        return new AppDbContext(optionsBuilder.Options);
    }
}
