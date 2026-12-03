namespace jewel.Domain.Model;

public class PostCommentModel
{
    public int PostId { get; set; }
    public int ProfileId { get; set; }
    public int? ParentCommentId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navegações
    public PostModel Post { get; set; } = null!;
    public ProfileModel Profile { get; set; } = null!;
    public PostCommentModel? ParentComment { get; set; }
    public ICollection<PostCommentModel> Replies { get; set; } = [];
}