namespace jewel.Domain.Model;

public class AlbumReviewModel
{
    public int ProfileId { get; set; }
    public int AlbumId { get; set; }
    public decimal Rating { get; set; }
    public string? ReviewText { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navegações
    public ProfileModel Profile { get; set; } = null!;
    public AlbumModel Album { get; set; } = null!;
}