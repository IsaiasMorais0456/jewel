using jewel.Domain.Exceptions;

namespace jewel.Domain.Model;

public class ArtistModel : BaseModel
{
    public string Name { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public string? PhotoUrl { get; set; }

    // Navegações
    public ICollection<AlbumModel> Albums { get; set; } = [];
}