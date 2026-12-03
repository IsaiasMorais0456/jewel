using jewel.Domain.Exceptions;

namespace jewel.Domain.Model;

public class TopFourAlbumModel : BaseModel
{
    public int ProfileId { get; set; }
    public int AlbumId { get; set; }
    public int Position { get; set; }

    // Navegações
    public ProfileModel Profile { get; set; } = null!;
    public AlbumModel Album { get; set; } = null!;
}