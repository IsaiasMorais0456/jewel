using System.Runtime;
using jewel.Domain.Enums;
using jewel.Domain.Exceptions;

namespace jewel.Domain.Model;

public class CollectionItemModel : BaseModel
{
    public int ProfileId { get; set; }
    public int AlbumId { get; set; }
    public PackagingFormat PackagingFormat { get; set; }
    public LaunchType LaunchType { get; set; }
    public string? MediaCode { get; set; }
    public AcquisitionOrigin AcquisitionOrigin { get; set; }
    public CollectionItemType CollectionItemType { get; set; }
    public DateOnly? AcquisitionDate { get; set; }
    public ConservationState ConservationState { get; set; }
    public PrivacyType PrivacyType { get; set; } = PrivacyType.Public;
    public string? Observation { get; set; }

    public ProfileModel Profile { get; set; } = null!;
    public AlbumModel Album { get; set; } = null!;
    public ICollection<CollectionItemPhotoModel> Photos { get; set; } = [];
    public ICollection<PostModel> Posts { get; set; } = [];
}