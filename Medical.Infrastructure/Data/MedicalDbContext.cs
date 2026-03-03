
using Medical.Domain.Entities;
using Medical.Domain.Enums;

using Medical.Domain.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Medical.Infrastructure.Data;

public partial class MedicalDbContext : IdentityDbContext<ApplicationUser>
{
   

    public MedicalDbContext(DbContextOptions<MedicalDbContext> options)
        : base(options)
    {
    }
    public virtual DbSet<OtpCode> OtpCodes { get; set; }
    public virtual DbSet<ChatMessage> ChatMessages { get; set; }

    public virtual DbSet<ChatSession> ChatSessions { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<ContactInfo> ContactInfos { get; set; }

    public virtual DbSet<DoctorAppointment> DoctorAppointments { get; set; }

    public virtual DbSet<DoctorProfile> DoctorProfiles { get; set; }

    public virtual DbSet<DoctorReview> DoctorReviews { get; set; }

    public virtual DbSet<DoctorWorkingHour> DoctorWorkingHours { get; set; }

    public virtual DbSet<FAQQuestion> FAQQuestions { get; set; }

    public virtual DbSet<Language> Languages { get; set; }

    public virtual DbSet<MedicalSpecialty> MedicalSpecialties { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<PageType> PageTypes { get; set; }

    public virtual DbSet<PatientBooking> PatientBookings { get; set; }

    public virtual DbSet<PatientFavoriteDoctor> PatientFavoriteDoctors { get; set; }

    public virtual DbSet<PatientSupportTicket> PatientSupportTickets { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<StaticPage> StaticPages { get; set; }

    public virtual DbSet<UserProfile> UserProfiles { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ChatMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChatMess__3214EC07F4F705FA");

            entity.Property(e => e.SenderId).HasMaxLength(450);
            entity.Property(e => e.SentAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.ChatSession).WithMany(p => p.ChatMessages)
                .HasForeignKey(d => d.ChatSessionId)
                .HasConstraintName("FK_ChatMessages_Session");

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(d => d.SenderId)
                .HasConstraintName("FK__ChatMessa__Sende__19AACF41");

        });

        modelBuilder.Entity<ChatSession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChatSess__3214EC076237C1F7");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PatientId).HasMaxLength(450);

            entity.HasOne(d => d.Doctor).WithMany(p => p.ChatSessions)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChatSessions_Doctor");

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChatSessions_Patient");
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cities__3214EC077283D3F2");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(450);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ShortTitle).HasMaxLength(50);
            entity.Property(e => e.Title).HasMaxLength(150);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(450);
        });

        modelBuilder.Entity<ContactInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ContactI__3214EC0745A3C60F");

            entity.ToTable("ContactInfo");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(450);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FacebookUrl).HasMaxLength(300);
            entity.Property(e => e.InstagramUrl).HasMaxLength(300);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.OfficeAddress).HasMaxLength(300);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.TwitterUrl).HasMaxLength(300);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(450);
        });

        modelBuilder.Entity<DoctorAppointment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DoctorWo__3214EC073CD0D642");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Doctor).WithMany(p => p.DoctorAppointments)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK__DoctorApp__Docto__25518C17");

            entity.HasOne(d => d.WorkingHour).WithMany(p => p.DoctorAppointments)
                .HasForeignKey(d => d.WorkingHourId)
                .HasConstraintName("FK__DoctorApp__Worki__17C286CF");
        });

        modelBuilder.Entity<DoctorProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DoctorPr__3214EC0735B72BDF");

            entity.Property(e => e.AverageRating)
                .HasDefaultValue(0.00m)
                .HasColumnType("decimal(3, 2)");
            entity.Property(e => e.ClinicName).HasMaxLength(200);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(450);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ProfileImage).HasMaxLength(450);
            entity.Property(e => e.TotalReviews).HasDefaultValue(0);
            entity.Property(e => e.Latitude).HasColumnType("float");
            entity.Property(e => e.Longitude).HasColumnType("float");
            entity.Property(e => e.YearsOfExperience).HasColumnType("int");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(450);
            entity.Property(e => e.UserId).HasMaxLength(450);

            entity.HasOne(d => d.City).WithMany(p => p.DoctorProfiles)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__DoctorPro__CityI__2B0A656D");

            entity.HasOne(d => d.Specialty).WithMany(p => p.DoctorProfiles)
                .HasForeignKey(d => d.SpecialtyId)
                .HasConstraintName("FK_DoctorProfiles_Specialty");

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_DoctorProfiles_User");
        });

        modelBuilder.Entity<DoctorReview>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DoctorRe__3214EC0761BAEB01");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UserId).HasMaxLength(450);

            entity.HasOne(d => d.Doctor).WithMany(p => p.DoctorReviews)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK_DoctorReviews_Doctor");

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DoctorReviews_User");
        });

        modelBuilder.Entity<DoctorWorkingHour>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DoctorWo__3214EC076789AAE9");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime");

            entity.Property(e => e.DayOfWeek)
                .HasConversion<byte>()
                .HasColumnType("tinyint");

            entity.HasOne(d => d.Doctor)
                .WithMany(p => p.DoctorWorkingHours)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK_DoctorWorkingHours_Doctor");
        });


        modelBuilder.Entity<FAQQuestion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FAQQuest__3214EC075D4244A4");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(450);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(450);
        });

        modelBuilder.Entity<Language>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Language__3214EC079BE97269");

            entity.Property(e => e.Code).HasMaxLength(10);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(450);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(450);
        });

        modelBuilder.Entity<MedicalSpecialty>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MedicalS__3214EC072F3C62B1");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(450);
            entity.Property(e => e.Title).HasMaxLength(150);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(450);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK__Notifica__3214EC070E8BF627");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.Property(e => e.Message)
                .HasMaxLength(500);

            entity.Property(e => e.Title)
                .HasMaxLength(200);

            entity.Property(e => e.UserId)
                .HasMaxLength(450);

            entity.Property(e => e.NotificationType)
                .HasConversion<byte>()
                .HasColumnType("tinyint");

            entity.Property(e => e.IsRead)
                .HasDefaultValue(false);

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Notifications_User");
        });


        modelBuilder.Entity<PageType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PageType__3214EC075289C897");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(450);
            entity.Property(e => e.Title).HasMaxLength(150);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(450);
        });

        modelBuilder.Entity<PatientBooking>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PatientB__3214EC0706C4707C");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.Property(e => e.FullName)
                .HasMaxLength(150);

            entity.Property(e => e.PatientId)
                .HasMaxLength(450);

            entity.Property(e => e.ReasonForVisit)
                .HasMaxLength(500);

            entity.Property(e => e.BookingFor)
                .HasConversion<byte>()
                .HasColumnType("tinyint");

            entity.Property(e => e.Gender)
                .HasConversion<byte>()
                .HasColumnType("tinyint");

            entity.Property(e => e.Status)
                .HasConversion<byte>()
                .HasColumnType("tinyint")
                .HasDefaultValue(BookingStatus.Pending);

            entity.HasOne(d => d.DoctorAppointment)
                .WithMany(p => p.PatientBookings)
                .HasForeignKey(d => d.DoctorAppointmentId)
                .HasConstraintName("FK_PatientBookings_DoctorAppointment");

            entity.HasOne(d => d.Doctor)
                .WithMany(p => p.PatientBookings)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PatientBookings_Doctor");

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PatientBookings_Patient");
        });


        modelBuilder.Entity<PatientFavoriteDoctor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PatientF__3214EC075F353BD5");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UserId).HasMaxLength(450);

            entity.HasOne(d => d.Doctor).WithMany(p => p.PatientFavoriteDoctors)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PatientFavoriteDoctors_Doctor");

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_PatientFavoriteDoctors_User");
        });

        modelBuilder.Entity<PatientSupportTicket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PatientS__3214EC073D8AFB42");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Subject).HasMaxLength(300);
            entity.Property(e => e.UserId).HasMaxLength(450);

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_PatientSupportTickets_User");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Payments__3214EC07361DBB6D");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(10, 2)");

            entity.Property(e => e.PaymentStatus)
                .HasConversion<byte>()
                .HasColumnType("tinyint");

            entity.Property(e => e.TransactionRef)
                .HasMaxLength(200);

            entity.HasOne(d => d.Booking)
                .WithMany(p => p.Payments)
                .HasForeignKey(d => d.BookingId)
                .HasConstraintName("FK_Payments_Booking");
        });


        modelBuilder.Entity<StaticPage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StaticPa__3214EC071EC5D0DD");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(450);
            entity.Property(e => e.DisplayOrder).HasDefaultValue(1);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PageTypeId).HasComment(" -- 1 = AboutUs\r\n    -- 2 = OurMission\r\n    -- 3 = OurVision\r\n    -- 4 = WhyChooseUs\r\n    -- 5 = PrivacyPolicy\r\n    -- 6 = TermsConditions\r\n    --7 = JoinOurTeam");
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(450);

            entity.HasOne(d => d.PageTypeNavigation).WithMany(p => p.StaticPages)
                .HasForeignKey(d => d.PageTypeId)
                .HasConstraintName("FK__StaticPag__PageT__09746778");
        });

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserProf__3214EC079C15F002");

            entity.Property(e => e.Bio).HasMaxLength(300);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(450);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.EmailNotificationsEnabled).HasDefaultValue(false);
            entity.Property(e => e.EmergencyContactName).HasMaxLength(150);
            entity.Property(e => e.EmergencyContactPhone).HasMaxLength(50);
            entity.Property(e => e.EmergencyRelationship).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsProfileVisible).HasDefaultValue(true);
            entity.Property(e => e.MarketingNotificationsEnabled).HasDefaultValue(false);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.PushNotificationsEnabled).HasDefaultValue(false);
            entity.Property(e => e.ShowActivityStatus).HasDefaultValue(true);
            entity.Property(e => e.SmsNotificationsEnabled).HasDefaultValue(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(450)
                .HasDefaultValue("");
            entity.Property(e => e.ApplicationUserId).HasMaxLength(450);
            entity.Property(e => e.Latitude).HasColumnType("float");
            entity.Property(e => e.Longitude).HasColumnType("float");

            entity.HasOne(d => d.PreferredLanguage).WithMany(p => p.UserProfiles)
                .HasForeignKey(d => d.PreferredLanguageId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__UserProfi__Prefe__01142BA1");

          
          entity.HasOne(up => up.ApplicationUser)
        .WithOne(u => u.UserProfile)
        .HasForeignKey<UserProfile>(up => up.ApplicationUserId)
             .HasConstraintName("FK_UserProfiles_User");

            modelBuilder.Entity<PageType>().HasData(
            new PageType { Id = 1, Title = "About Us" },
            new PageType { Id = 2, Title = "Our Mission" },
            new PageType { Id = 3, Title = "Our Vision" },
            new PageType { Id = 4, Title = "Why Choose Us" },
            new PageType { Id = 5, Title = "Privacy Policy" },
            new PageType { Id = 6, Title = "Terms & Conditions" },
            new PageType
            {
                Id = 7,
                Title = "Join Our Team"
            });

            OnModelCreatingPartial(modelBuilder);
        });
    }



    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
