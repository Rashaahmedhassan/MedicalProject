
using System;
using System.Collections.Generic;
using Medical.Domain.Common;
using Medical.Domain.Identity;

namespace Medical.Domain.Entities
{
    public class UserProfile : BaseEntity
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;
        public virtual ApplicationUser applicationUser { get; set; }= null!;

        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;

        public string FullName { get; set; } = null!;

     
        public string? Image {  get; set; } 
        public DateOnly? DateOfBirth { get; set; }

        public byte? Gender { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }

        public string? EmergencyContactName { get; set; }

        public string? EmergencyContactPhone { get; set; }

        public string? EmergencyRelationship { get; set; }

        public bool IsActive { get; set; }

        public int? PreferredLanguageId { get; set; }

        public int? Age { get; set; }

        public bool IsProfileVisible { get; set; }

        public bool ShowActivityStatus { get; set; }

        public bool AllowDataSharing { get; set; }

        public bool TwoFactorEnabled { get; set; }

        public string? Bio { get; set; }

        public string? HaveDisease { get; set; }

        public bool? EmailNotificationsEnabled { get; set; }

        public bool? PushNotificationsEnabled { get; set; }

        public bool? SmsNotificationsEnabled { get; set; }

        public bool? MarketingNotificationsEnabled { get; set; }

        public bool? IsOnline { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public virtual Language? PreferredLanguage { get; set; }

        
    }
}
