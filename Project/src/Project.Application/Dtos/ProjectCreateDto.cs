namespace Project.Application.Dtos;

public class ProjectCreateDto
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Budget { get; set; }
    public string Manager { get; set; }
    public string Status { get; set; }
    public int Priority { get; set; }
}
