
using Medical.Domain.Common;

namespace Medical.Domain.Entities;

public class Language : BaseEntity
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Code { get; set; } = null!;

    public bool IsActive { get; set; }
    

    public virtual ICollection<UserProfile> UserProfiles { get; set; } = new List<UserProfile>();
}
