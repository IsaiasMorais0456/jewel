using jewel.Domain.Enums;

namespace jewel.Domain.Model;

public class PostMediaModel
{
    public int PostId { get; set; }
    public string MediaUrl { get; set; } = string.Empty;
    public PostMediaType MediaType { get; set; }
    public int Order { get; set; }

    // Navegação
    public PostModel Post { get; set; } = null!;
}