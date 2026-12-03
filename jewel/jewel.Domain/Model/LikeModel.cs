namespace jewel.Domain.Model;

public class LikeModel
{
    public int ProfileId { get; set; }
    public int PostId { get; set; }
    public DateTime LikedAt { get; set; } = DateTime.UtcNow;

    // Navegações
    public ProfileModel Profile { get; set; } = null!;
    public PostModel Post { get; set; } = null!;
}