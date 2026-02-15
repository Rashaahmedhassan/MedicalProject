using Medical.Domain.Identity;
﻿

using Medical.Application.Interfaces;
using Medical.Domain.IRepositories;
using Medical.Infrastructure.Data;
using Medical.Infrastructure.Generic;
using Medical.Application.Interfaces.IPaymentService;
using Medical.Domain.Identity;
using Medical.Domain.IRepositories;

using Medical.Infrastructure.Options.Payment;
using Medical.Infrastructure.PaymentServices;
using Medical.Infrastructure.Repositories;
using Medical.Infrastructure.TokenServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Medical.Domain.ITokenServices;
using Medical.Application.Interfaces;

namespace Medical.Infrastructure
{
    public static class InfrastructureDependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<MedicalDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            // Identity
            services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequiredLength = 6;
            })
            .AddEntityFrameworkStores<MedicalDbContext>()
            .AddDefaultTokenProviders();

            // inject entities
            services.AddScoped<IUserProfileRepository, UserProfileRepostiory>();
            services.AddScoped<IPatientBokingRepostiory, PatientBokingRepostitory>();
            services.AddScoped<ILanguageRePository, LanguageRepository>();

            services.Configure<StripeSettings>(
                configuration.GetSection("StripeSettings"));

            services.AddHttpContextAccessor();

            services.AddScoped<IPaymentService, StripePaymentService>();
            services.AddScoped<IDoctorWorkingHourRepository, DoctorWorkingHourRepository>();
            services.AddScoped<IDoctorAppointmentRepository, DoctorAppointmentRepository>();
            services.AddScoped<IPatientBookingRepository, PatientBookingRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();


            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));



            services.AddScoped<IChatRepository,ChatRepository>();  
            services.AddScoped<IDoctorRepository, DoctorRepository>();

            return services;
        }
    }
}