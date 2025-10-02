using TaskNest.Application.Dtos;
using TaskNest.Application.Services;

namespace TaskNest.Api.Endpoints;

public static class TaskEndpoint
{
    public static IEndpointRouteBuilder MapProjectEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/projects");

        group.MapGet("/", async (ITaskService service) =>
        {
            var projects = await service.GetAllAsync();
            return Results.Ok(projects);
        });

        group.MapGet("/{id:long}", async (long id, ITaskService service) =>
        {
            var project = await service.GetByIdAsync(id);
            return project is not null ? Results.Ok(project) : Results.NotFound();
        });

        group.MapGet("/paged", async (int skip, int take, ITaskService service) =>
        {
            var filter = new TaskFilterParams
            {
                Skip = skip,
                Take = take
            };

            var projects = await service.GetAllPagedAsync(filter);
            return Results.Ok(projects);
        });

        group.MapPost("/", async (TaskCreateDto dto, ITaskService service) =>
        {
            await service.AddAsync(dto);
            return Results.Created($"/projects", dto);
        });

        group.MapPut("/{id:long}", async (long id, TaskUpdateDto dto, ITaskService service) =>
        {
            await service.UpdateAsync(id, dto);
            return Results.NoContent();
        });


        group.MapDelete("/{id:long}", async (long id, ITaskService service) =>
        {
            await service.RemoveAsync(id);
            return Results.NoContent();
        });

        return app;
    }
}
