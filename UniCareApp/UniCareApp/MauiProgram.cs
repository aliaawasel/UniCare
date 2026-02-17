using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using Plugin.Maui.Audio;
using System.Globalization;
using Microsoft.Extensions.Localization;
using UniCare.Domain.Entities;
using UniCareApp.Components.Pages;
using UniCareApp.Services;
using UniCareApp.Shared.Interfaces;
using UniCareApp.Shared.Services;
using UniCareApp.ViewModels;

using Microsoft.Extensions.DependencyInjection;

namespace UniCareApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });
            builder.Services.AddLocalization();
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en");
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en");

            builder.Services.AddSingleton(AudioManager.Current);
            builder.Services.AddSingleton<IFormFactor, FormFactor>();
            var baseUri = "https://unicareapi.runasp.net/";
            builder.Services.AddHttpClient<AccountApiService>(c => c.BaseAddress = new Uri(baseUri));
            builder.Services.AddHttpClient<SettingsApiService>(c => c.BaseAddress = new Uri(baseUri));
            builder.Services.AddHttpClient<MaintenanceRequestApiService>(c => c.BaseAddress = new Uri(baseUri));
            builder.Services.AddHttpClient<CustomerAddressApiService>(c => c.BaseAddress = new Uri(baseUri));

            //// تسجيل الـ ViewModels و Pages
            builder.Services.AddTransient<AppHomePage>();
            builder.Services.AddTransient<OnboardingPage>();
            builder.Services.AddTransient<RegisterationPage>();
            builder.Services.AddTransient<MaintenanceRequestsPage>();
            builder.Services.AddTransient<SignInPage>();
            builder.Services.AddTransient<SendOtpPage>();
            builder.Services.AddTransient<AddressesPage>();


            builder.Services.AddTransient<OnboardingViewModel>();

            // Authentication / Authorization
            builder.Services.AddAuthorizationCore();
            builder.Services.AddScoped<CustomAuthStateProvider>();
            builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
            builder.Services.AddScoped<ISecureStorageService, BrowserStorageService>();


            // Add device-specific services used by the UniCareApp.Shared project
            builder.Services.AddSingleton<IFormFactor, FormFactor>();

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
