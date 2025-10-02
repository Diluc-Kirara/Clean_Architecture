using Microsoft.EntityFrameworkCore;
using TicketSystem.Application.Interfaces;
using TicketSystem.Domain.Entities;

namespace TicketSystem.Infrastructure.Persistence.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _context;
    public TicketRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task InsertAsync(Ticket ticket)
    {
        await _context.Tickets.AddAsync(ticket);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(Ticket ticket)
    {
        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Ticket>> SelectAllAsync()
    {
        return await _context.Tickets.ToListAsync();
    }

    public async Task<List<Ticket>> SelectAllPagedAsync(int skip, int take)
    {
        return await _context.Tickets
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task<Ticket?> SelectByIdAsync(long id)
    {
        return await _context.Tickets
            .FirstOrDefaultAsync(t => t.TicketId == id);
    }

    public async Task UpdateAsync(Ticket ticket)
    {
        _context.Tickets.Update(ticket);
        await _context.SaveChangesAsync();
    }
}
