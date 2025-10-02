using BlogPost.Application.Service;
using Microsoft.Extensions.DependencyInjection;

namespace BlogPost.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IBlogPostService, BlogPostService>();

        return services;
    }
}