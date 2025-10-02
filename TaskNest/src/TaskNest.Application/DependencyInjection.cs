using Microsoft.Extensions.DependencyInjection;
using TaskNest.Application.Services;

namespace TaskNest.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITaskService, TaskService>();

        return services;
    }
}

