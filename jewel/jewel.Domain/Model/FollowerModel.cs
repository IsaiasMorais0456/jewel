using jewel.Domain.Enums;
using jewel.Domain.Exceptions;

namespace jewel.Domain.Model;

public class FollowerModel : BaseModel
{
    public int FollowerProfileId { get; set; }
    public int FollowedProfileId { get; set; }
    public FollowerStatus Status  { get; set; } = FollowerStatus.Active;
    public DateTime FollowedAt { get; set; } = DateTime.UtcNow;

    public ProfileModel FollowerProfile { get; set; } = null!;
    public ProfileModel FollowedProfile { get; set; } = null!;
}