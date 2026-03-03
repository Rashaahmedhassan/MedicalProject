using Medical.Application.Interfaces;
using Medical.Application.Services;
using Medical.Application.Services.AccountServices;
using Medical.Application.Services.BookingServices;
using Medical.Application.Services.DoctorServices;
using Medical.Application.Services.Chat;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Medical.Application.Interfaces.IAccountServices;
using Medical.Application.Interfaces.IBookingServices;
using Medical.Application.Interfaces.IDoctorServices;

namespace Medical.Application
{
    public static class ApplicationDependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // AutoMapper
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            // Services
            services.AddScoped<IUserProfilesServices, UserProfileServices>();
            services.AddScoped<IChatService, ChatService>();
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IAccountService, AccounttService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IDoctorService, DoctorService>();

            return services;
        }
    }
   
}
