using jewel.Domain.Enums;

namespace jewel.Domain.Model;

public class PostModel
{
    public int ProfileId { get; set; }
    public int? CollectionItemId { get; set; }
    public int? AlbumId { get; set; }
    public int? MusicId { get; set; }
    public string? Caption { get; set; }
    public string? Location { get; set; }
    public PrivacyType Privacy { get; set; } = PrivacyType.Public;
    public bool AllowComments { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ProfileModel Profile { get; set; } = null!;
    public CollectionItemModel? CollectionItem { get; set; }
    public AlbumModel? Album { get; set; }
    public MusicModel? Music { get; set; }
    public ICollection<PostMediaModel> Medias { get; set; } = [];
    public ICollection<LikeModel> Likes { get; set; } = [];
    public ICollection<PostCommentModel> Comments { get; set; } = [];
}