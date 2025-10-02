using CommentSystem.Application.Dtos;
using CommentSystem.Application.Services;

namespace CommentSystem.Api.Endpoints;

public static class CommentEndpoints
{
    public static IEndpointRouteBuilder MapCommentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/comments");

        group.MapGet("/", async (ICommentService service) =>
        {
            var comments = await service.GetAllAsync();
            return Results.Ok(comments);
        });

        group.MapGet("/{id:long}", async (long id, ICommentService service) =>
        {
            var comment = await service.GetByIdAsync(id);
            return comment is not null ? Results.Ok(comment) : Results.NotFound();
        });

        group.MapGet("/paged", async (int skip, int take, ICommentService service) =>
        {
            var filter = new CommentFilterParams
            {
                Skip = skip,
                Take = take
            };

            var projects = await service.GetAllPagedAsync(filter);
            return Results.Ok(projects);
        });

        group.MapPost("/", async (CommentCreateDto dto, ICommentService service) =>
        {
            await service.AddAsync(dto);
            return Results.Created("/comments", dto);
        });

        group.MapPut("/{id:long}", async (long id, CommentUpdateDto dto, ICommentService service) =>
        {
            await service.UpdateAsync(id, dto);
            return Results.NoContent();
        });

        group.MapDelete("/{id:long}", async (long id, ICommentService service) =>
        {
            await service.RemoveAsync(id);
            return Results.NoContent();
        });

        return app;
    }
}
