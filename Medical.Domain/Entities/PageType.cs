using System;
using System.Collections.Generic;
using Medical.Domain.Common;

namespace Medical.Domain.Entities;

public class PageType : BaseEntity
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public virtual ICollection<StaticPage> StaticPages { get; set; } = new List<StaticPage>();
}
