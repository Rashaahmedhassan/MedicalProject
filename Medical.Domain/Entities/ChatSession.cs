using System;
using System.Collections.Generic;
using Medical.Domain.Common;

namespace Medical.Domain.Entities;

public class ChatSession : BaseEntity
{
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public string PatientId { get; set; } = null!;


    public virtual ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();

    public virtual DoctorProfile Doctor { get; set; } = null!;

}
