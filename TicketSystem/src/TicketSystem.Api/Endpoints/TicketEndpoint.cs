using TicketSystem.Application.Dtos;
using TicketSystem.Application.Services;

namespace TicketSystem.Api.Endpoints;

public static class TicketEndpoint
{
    public static IEndpointRouteBuilder MapTicketEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/tickets");

        group.MapGet("/", async (ITicketService service) =>
        {
            var tickets = await service.GetAllAsync();
            return Results.Ok(tickets);
        });

        group.MapGet("/paged", async (int skip, int take, ITicketService service) =>
        {
            var filter = new TicketPagesParams
            {
                Skip = skip,
                Take = take
            };

            var projects = await service.GetAllPagedAsync(filter);
            return Results.Ok(projects);
        }); ;

        group.MapGet("/{id:long}", async (long id, ITicketService service) =>
        {
            var ticket = await service.GetByIdAsync(id);
            return ticket is not null ? Results.Ok(ticket) : Results.NotFound();
        });

        group.MapPost("/", async (TicketCreateDto dto, ITicketService service) =>
        {
            await service.AddAsync(dto);
            return Results.Created($"/tickets", dto);
        });

        group.MapPut("/{id:long}", async (long id, TicketUpdateDto dto, ITicketService service) =>
        {
            await service.UpdateAsync(id, dto);
            return Results.NoContent();
        });

        group.MapDelete("/{id:long}", async (long id, ITicketService service) =>
        {
            await service.RemoveAsync(id);
            return Results.NoContent();
        });

        return app;
    }
}
