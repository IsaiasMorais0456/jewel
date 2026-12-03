using jewel.Domain.Exceptions;

namespace jewel.Domain.Model;

public class MusicModel : BaseModel
{
    public int AlbumId { get; set; }
    public int TrackNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Featuring { get; set; }
    public TimeSpan Duration { get; set; }
}