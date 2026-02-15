using System;
using System.Collections.Generic;
namespace Medical.Domain.Entities;

public class ChatMessage
{
    public int Id { get; set; }

    public int ChatSessionId { get; set; }

    public string SenderId { get; set; } = null!;

    public string MessageText { get; set; } = null!;

    public bool IsRead { get; set; }

    public byte? MessageType { get; set; }

    public DateTime? SentAt { get; set; }

    public virtual ChatSession ChatSession { get; set; } = null!;
}
