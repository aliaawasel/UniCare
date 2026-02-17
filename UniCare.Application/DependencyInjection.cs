using Microsoft.Extensions.DependencyInjection;
using UniCare.Application.Interfaces;
using UniCare.Application.Services;
using UniCare.Domain.Interfaces;

namespace UniCare.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IMaintenanceRequestService, MaintenanceRequestService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IDeviceService, DeviceService>();
            services.AddScoped<ISettingsService, SettingsService>();
            services.AddScoped<ICustomerAddressService, CustomerAddressService>();




            return services;


        }
    }
}
