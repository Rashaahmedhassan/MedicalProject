using System;
using System.Collections.Generic;
using Medical.Domain.Common;

namespace Medical.Domain.Entities;

public class StaticPage : BaseEntity
{
    public int Id { get; set; }

    /// <summary>
    ///  -- 1 = AboutUs
    ///     -- 2 = OurMission
    ///     -- 3 = OurVision
    ///     -- 4 = WhyChooseUs
    ///     -- 5 = PrivacyPolicy
    ///     -- 6 = TermsConditions
    ///     --7 = JoinOurTeam
    /// </summary>
    public int PageTypeId { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }
    

    public virtual PageType PageTypeNavigation { get; set; } = null!;
}
