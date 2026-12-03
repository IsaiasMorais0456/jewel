using jewel.Domain.Enums;
using jewel.Domain.Exceptions;

namespace jewel.Domain.Model;

public class AlbumModel : BaseModel
{
    public int? ArtistId { get; set; } // Null permitido para coletâneas de vários artistas
    public string Title { get; set; } = string.Empty;
    public string? Featuring { get; set; }
    public string CoverUrl { get; set; } = string.Empty;
    public int TrackCount { get; set; }
    public TimeSpan TotalDuration { get; set; }
    public LaunchType LaunchType { get; set; }
    public int ReleaseYear { get; set; }
    
    public ArtistModel? Artist { get; set; }
    public ICollection<MusicModel> Tracks { get; set; } = [];
    public ICollection<CollectionItemModel> CollectionItems { get; set; } = []; // Verificar 
    public ICollection<WishItemModel> WishItems { get; set; } = [];
    public ICollection<AlbumReviewModel> Reviews { get; set; } = [];
    public ICollection<PostModel> Posts { get; set; } = [];
}