using System;
using System.Collections.Generic;
using Medical.Domain.Common;

namespace Medical.Domain.Entities;

public class ContactInfo :BaseEntity
{
    public int Id { get; set; }

    public string OfficeAddress { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? FacebookUrl { get; set; }

    public string? TwitterUrl { get; set; }

    public string? InstagramUrl { get; set; }

    public bool IsActive { get; set; }
    
}
