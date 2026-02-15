using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.DTOs.Chating
{
    public class SendMessageDto
    {
        public int ChatSessionId { get; set; }
        public string SenderId { get; set; } = null!;
        public string MessageText { get; set; } = null!;
        public byte? MessageType { get; set; } // Text, Image, Voice...
    }

}
