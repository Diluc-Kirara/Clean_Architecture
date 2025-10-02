namespace Project.Application.Dtos;

public class ProjectUpdateDto
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Budget { get; set; }
    public string Manager { get; set; } = default!;
    public string Status { get; set; } = default!;
    public int Priority { get; set; }
}
