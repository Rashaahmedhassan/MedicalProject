using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.DTOs.StaticPage
{
    public class StaticPageReadDto 
    {
        public int Id { get; set; }
        public int PageTypeId { get; set; }

        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;

        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}