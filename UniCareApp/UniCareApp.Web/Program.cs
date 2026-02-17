using Microsoft.AspNetCore.Components.Authorization;
using UniCare.Shared.Services;
using UniCareApp.Shared.Interfaces;
using UniCareApp.Shared.Services;
using UniCareApp.Web.Components;
using UniCareApp.Web.Services;

namespace UniCareApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            // Add device-specific services used by the UniCareApp.Shared project
            builder.Services.AddSingleton<IFormFactor, FormFactor>();
            var baseUri = "https://unicareapi.runasp.net/";
            builder.Services.AddHttpClient<SettingsApiService>(client =>
            {
                client.BaseAddress = new Uri(baseUri);
            });

            builder.Services.AddHttpClient<RoleApiService>(client =>
            {
                client.BaseAddress = new Uri(baseUri);
            });
            builder.Services.AddHttpClient<AccountApiService>(client =>
            {
                client.BaseAddress = new Uri(baseUri);
            }); builder.Services.AddHttpClient<MaintenanceRequestApiService>(client =>
            {
                client.BaseAddress = new Uri(baseUri);
            }); builder.Services.AddHttpClient<UserApiService>(client =>
            {
                client.BaseAddress = new Uri(baseUri);
            });
            builder.Services.AddHttpClient<CustomerAddressApiService>(client =>
            {
                client.BaseAddress = new Uri(baseUri);
            });
            builder.Services.AddHttpClient<DeviceApiService>(client =>
            {
                client.BaseAddress = new Uri(baseUri);
            });



            builder.Services.AddAuthorizationCore();
            builder.Services.AddScoped<CustomAuthStateProvider>();
            builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
            builder.Services.AddScoped<ISecureStorageService, BrowserStorageService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode()
                .AddAdditionalAssemblies(typeof(UniCareApp.Shared._Imports).Assembly);

            app.Run();
        }
    }
}
