using TicketSystem.Application.Dtos;
using TicketSystem.Application.Interfaces;
using TicketSystem.Domain.Entities;

namespace TicketSystem.Application.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _repository;

    public TicketService(ITicketRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<TicketGetDto>> GetAllAsync()
    {
        var tickets = await _repository.SelectAllAsync();
        return tickets.Select(t => new TicketGetDto
        {
            TicketId = t.TicketId,
            TicketNumber = t.TicketNumber,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            Priority = t.Priority,
            Reporter = t.Reporter,
            AssignedTo = t.AssignedTo,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt
        }).ToList();
    }

    public async Task<List<TicketGetDto>> GetAllPagedAsync(TicketPagesParams filterParams)
    {
        var tickets = await _repository.SelectAllPagedAsync(filterParams.Skip, filterParams.Take);
        return tickets.Select(t => new TicketGetDto
        {
            TicketId = t.TicketId,
            TicketNumber = t.TicketNumber,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            Priority = t.Priority,
            Reporter = t.Reporter,
            AssignedTo = t.AssignedTo,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt
        }).ToList();
    }

    public async Task<TicketGetDto?> GetByIdAsync(long id)
    {
        var t = await _repository.SelectByIdAsync(id);
        return t is null ? null : new TicketGetDto
        {
            TicketId = t.TicketId,
            TicketNumber = t.TicketNumber,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            Priority = t.Priority,
            Reporter = t.Reporter,
            AssignedTo = t.AssignedTo,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt
        };
    }

    public async Task AddAsync(TicketCreateDto dto)
    {
        var ticket = new Ticket
        {
            TicketNumber = dto.TicketNumber,
            Title = dto.Title,
            Description = dto.Description,
            Status = dto.Status,
            Priority = dto.Priority,
            Reporter = dto.Reporter,
            AssignedTo = dto.AssignedTo,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _repository.InsertAsync(ticket);
    }

    public async Task UpdateAsync(long id ,TicketUpdateDto dto)
    {
        var ticket = await _repository.SelectByIdAsync(id);
        if (ticket == null)
            throw new KeyNotFoundException($"Project with Id={id} not found");

        ticket.TicketNumber = dto.TicketNumber;
        ticket.Title = dto.Title;
        ticket.Description = dto.Description;
        ticket.Status = dto.Status;
        ticket.Priority = dto.Priority;
        ticket.Reporter = dto.Reporter;
        ticket.AssignedTo = dto.AssignedTo;
        ticket.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(ticket);
    }

    public async Task RemoveAsync(long id)
    {
        var ticket = await _repository.SelectByIdAsync(id);
        if (ticket is null)
            throw new Exception("Ticket not found");

        await _repository.RemoveAsync(ticket);
    }
}
