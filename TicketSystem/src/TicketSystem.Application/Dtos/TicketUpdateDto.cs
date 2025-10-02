namespace TicketSystem.Application.Dtos;

public class TicketUpdateDto
{
    public string TicketNumber { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public string Status { get; set; } = default!;
    public int Priority { get; set; }
    public string Reporter { get; set; } = default!;
    public string AssignedTo { get; set; } = default!;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
