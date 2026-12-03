using jewel.Domain.Exceptions;

namespace jewel.Domain.Model;

public class ProfileModel : BaseModel
{
    public int UserId { get; set; }
    public string Nickname { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    
    
    public ICollection<CollectionItemModel> CollectionItems { get; set; } = [];
    public ICollection<WishItemModel> WishItems { get; set; } = [];
    public ICollection<AlbumReviewModel> AlbumReviews { get; set; } = [];
    public ICollection<TopFourAlbumModel> TopFourAlbums { get; set; } = [];
    public ICollection<TopFourMusicModel> TopFourMusics { get; set; } = [];
    public ICollection<PostModel> Posts { get; set; } = [];
    public ICollection<LikeModel> Likes { get; set; } = [];
    public ICollection<PostCommentModel> Comments { get; set; } = [];
    public ICollection<FollowerModel> Followers { get; set; } = [];
    public ICollection<FollowerModel> Following { get; set; } = [];
}