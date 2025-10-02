using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskNest.Application.Interfaces;
using TaskNest.Infrastructurre.Persistence;
using TaskNest.Infrastructurre.Persistence.Repositories;

namespace TaskNest.Infrastructurre;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, string environmentName)
    {
        if (environmentName != "Testing")
        {
            var connectionString = configuration.GetConnectionString("DatabaseConnection");

            services.AddDbContext<AppDbContext>(options =>
              options.UseSqlServer(connectionString));
        }

        services.AddScoped<ITaskRepository, TaskRepository>();

        return services;
    }
}
