using TicketSystem.Domain.Entities;

namespace TicketSystem.Application.Interfaces;

public interface ITicketRepository
{
    Task<Ticket?> SelectByIdAsync(long id);
    Task<List<Ticket>> SelectAllAsync();
    Task<List<Ticket>> SelectAllPagedAsync(int skip, int take);
    Task InsertAsync(Ticket ticket);
    Task UpdateAsync(Ticket ticket);
    Task RemoveAsync(Ticket ticket);
}
