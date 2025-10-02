using CommentSystem.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CommentSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICommentService, CommentService>();

        return services;
    }
}
