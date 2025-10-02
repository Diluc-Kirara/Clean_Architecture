using Microsoft.Extensions.DependencyInjection;
using TicketSystem.Application.Services;

namespace TicketSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITicketService, TicketService>();

        return services;
    }
}
