using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.DTOs.Chating
{
    public class EditMessageDto
    {
        public int MessageId { get; set; }
        public string NewMessageText { get; set; }
    }

}
