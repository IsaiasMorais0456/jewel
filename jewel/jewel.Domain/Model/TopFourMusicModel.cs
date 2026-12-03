using jewel.Domain.Exceptions;

namespace jewel.Domain.Model;

public class TopFourMusicModel : BaseModel
{
    public int ProfileId { get; set; }
    public int MusicId { get; set; }
    public int Position { get; set; }

    // Navegações
    public ProfileModel Profile { get; set; } = null!;
    public MusicModel Music { get; set; } = null!;
}