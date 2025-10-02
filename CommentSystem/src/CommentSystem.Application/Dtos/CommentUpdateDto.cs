namespace CommentSystem.Application.Dtos;

public class CommentUpdateDto
{
    public long PostId { get; set; }
    public string Author { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Likes { get; set; }
    public int Dislikes { get; set; }
    public string Status { get; set; } = string.Empty;
}
