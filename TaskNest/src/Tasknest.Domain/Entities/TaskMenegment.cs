namespace Tasknest.Domain.Entities;

public class TaskMenegment
{
    public long Id { get; set; }
    public string Title { get; set; }         
    public string Description { get; set; }    
    public string AssignedTo { get; set; }     
    public string Status { get; set; }         
    public int Priority { get; set; }      
    public DateTime DueDate { get; set; }    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string Notes { get; set; }         
}

