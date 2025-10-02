namespace CommentSystem.Application.Dtos;

public class CommentGetDto
{
    public long Id { get; set; }
    public long PostId { get; set; }
    public string Author { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int Likes { get; set; }
    public int Dislikes { get; set; }
    public string Status { get; set; } = string.Empty;
}
