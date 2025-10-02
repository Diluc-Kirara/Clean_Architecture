using TicketSystem.Application.Dtos;

namespace TicketSystem.Application.Services;

public interface ITicketService
{
    Task<TicketGetDto?> GetByIdAsync(long id);
    Task<List<TicketGetDto>> GetAllAsync();
    Task<List<TicketGetDto>> GetAllPagedAsync(TicketPagesParams filterParams);
    Task AddAsync(TicketCreateDto dto);
    Task UpdateAsync(long id, TicketUpdateDto dto);
    Task RemoveAsync(long id);
}
