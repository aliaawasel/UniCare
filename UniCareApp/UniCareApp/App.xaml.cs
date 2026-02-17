using OneSignalSDK.DotNet;
using OneSignalSDK.DotNet.Core.Debug;
using System.Globalization;
using UniCareApp.Components.Pages;

namespace UniCareApp
{
    public partial class App : Application
    {
        //public App()
        //{
        //    InitializeComponent();
        //}

        //protected override Window CreateWindow(IActivationState? activationState)
        //{
        //    return new Window(new MainPage()) { Title = "UniCareApp" };
        //}

        public static IServiceProvider Services { get; private set; }

        public App(IServiceProvider services)
        {
            InitializeComponent();
            //CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("ar");
            Services = services;
            OneSignal.Debug.LogLevel = LogLevel.VERBOSE;

            // تهيئة OneSignal بالـ App ID
            OneSignal.Initialize("feaf0502-d2c1-42ac-ac1d-b794909d6c84");

            // طلب إذن الإشعارات من المستخدم

            OneSignal.Notifications.RequestPermissionAsync(true);

            // التحقق من الـ Onboarding
            bool hasSeenOnboarding = Preferences.Get("HasSeenOnboarding", false);

            if (!hasSeenOnboarding)
            {
                // أول مرة: افتح Onboarding
                MainPage = new NavigationPage(Services.GetService<OnboardingPage>());

            }
            else
            {
                // المستخدم شاف Onboarding قبل كده: افتح LoginPage مباشرة
                MainPage = new NavigationPage(Services.GetService<SignInPage>());
            }

        }
    }
}
