using System;
namespace Medical.Application.DTOs.StaticPage
{
    public abstract class BaseStaticPageDto 
    {
        public int PageTypeId { get; set; }   // About / Privacy / Terms 
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}

