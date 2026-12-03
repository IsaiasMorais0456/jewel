using jewel.Domain.Enums;
using jewel.Domain.Exceptions;

namespace jewel.Domain.Model;

public class WishItemModel : BaseModel
{
    public int ProfileId { get; set; }
    public int AlbumId { get; set; }
    public WishMediaType DesiredMediaType { get; set; } = WishMediaType.Any;
    public WishPriority Priority { get; set; } = WishPriority.Medium;
    public int Order { get; set; }
    public string? TargetEdition { get; set; }
    public decimal? TargetPrice { get; set; }
    public string? ReferenceLink { get; set; }
    public string? Observation { get; set; }
    public PrivacyType Privacy { get; set; } = PrivacyType.Public;
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    
    public ProfileModel Profile { get; set; } = null!;
    public AlbumModel Album { get; set; } = null!;
}