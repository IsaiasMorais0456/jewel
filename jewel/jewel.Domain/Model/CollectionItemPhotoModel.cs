using jewel.Domain.Exceptions;

namespace jewel.Domain.Model;

public class CollectionItemPhotoModel : BaseModel
{
    public int CollectionItemId { get; set; }
    public string PhotoUrl { get; set; } = string.Empty;
    public int Order { get; set; }

    // Navegação
    public CollectionItemModel CollectionItem { get; set; } = null!;
}