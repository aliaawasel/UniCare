using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using UniCareApp.Resources.Strings;
using UniCareApp.Services;
using UniCareApp.Shared.Interfaces;
using UniCareApp.Shared.Services;

namespace UniCareApp.Components.Pages
{
    public partial class AppHomePage : ContentPage
    {
        private readonly ISecureStorageService _secureStorage;
        //private readonly MaintenanceRequestApiService _Mservice;
        private readonly AccountApiService _accountService;

        public AppHomePage(ISecureStorageService secureStorage, AccountApiService accountService)
        {
            InitializeComponent();
            _secureStorage = secureStorage;
            _accountService = accountService;

            FlowDirection = LocalizationService.CurrentFlowDirection;
        }

        private void SetEnglish(object sender, EventArgs e)
        {
            LocalizationService.SetLanguage("en");
            ReloadPage();
        }

        private void SetArabic(object sender, EventArgs e)
        {
            LocalizationService.SetLanguage("ar");
            ReloadPage();
        }

        private async void ReloadPage()
        {
            var newPage = new AppHomePage(_secureStorage, _accountService);

            Navigation.InsertPageBefore(newPage, this);
            await Navigation.PopAsync();
        }


        private async void OpenMaintenanceRequests(object sender, EventArgs e)
        {
            var page = App.Services.GetService<MaintenanceRequestsPage>();

            if (page == null)
            {
                await DisplayAlert("Error", "Failed to open page", "OK");
                return;
            }

            await Navigation.PushAsync(page);
        }

        private async void OpenContactInfo(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ContactInfoPage(_accountService, _secureStorage));
        }

        private async void OpenAddresses(object sender, EventArgs e)
        {
            var page = App.Services.GetService<AddressesPage>();

            if (page == null)
            {
                await DisplayAlert("Error", "Failed to open page", "OK");
                return;
            }

            await Navigation.PushAsync(page);
        }

        private async Task OpenLanguageMenuAsync(object sender, EventArgs e)
        {
            string action = await DisplayActionSheet(
                AppResources.ChooseLanguage,
                AppResources.Close,
                null,
                "English",
               "⁄—»Ì"
            );

            if (action == "English")
                SetEnglish(sender, e);
            else if (action == "⁄—»Ì")
                SetArabic(sender, e);
        }


        private async void LogoutButton_Clicked(object sender, EventArgs e)
        {
            // „”Õ «· Êﬂ‰ √Ê·«
            await _secureStorage.SetAsync("auth_token", "");

            // ≈‘⁄«— AuthStateProvider ≈–« „ÊÃÊœ
            if (App.Services.GetService<CustomAuthStateProvider>() is CustomAuthStateProvider customProvider)
            {
                customProvider.NotifyUserLogout();
            }

            // ≈⁄«œ… «· ÊÃÌÂ ·‘«‘…  ”ÃÌ· «·œŒÊ· Ê„‰⁄ «·⁄Êœ… ··’›Õ… «·Õ«·Ì…
            var signInPage = new SignInPage(_secureStorage, _accountService);
            Navigation.InsertPageBefore(signInPage, this);
            await Navigation.PopAsync();
        }

        private async void OpenProfileMenu(object sender, EventArgs e)
        {

            var info = await _secureStorage.GetUserInfoAsync();
            var userName = info.UserName;
            var shopName = info.ShopName;

            string action = await DisplayActionSheet(
                AppResources.Close, // “— «·≈€·«ﬁ
                null,
                null,
                AppResources.AccountInfo,
                AppResources.Language,
                AppResources.ContactInfo,
                AppResources.MyAddresses

            );

            if (action == AppResources.AccountInfo)
            {
                // Â‰« DisplayAlert ·«“„ ÌﬂÊ‰ await + —”«·… ’ÕÌÕ…
                await DisplayAlert(
                    AppResources.Profile,
                    $"{AppResources.Welcome} {userName}\n{shopName}",
                    "OK"
                );
            }
            else if (action == AppResources.Language)
            {
                await OpenLanguageMenuAsync(sender, e); // «” œ⁄«¡ ’ÕÌÕ
            }
            else if (action == AppResources.ContactInfo)
            {
                OpenContactInfo(sender, e);
            }
            else if (action == AppResources.MyAddresses)
            {
                OpenAddresses(sender, e);
            }
        }

    }
}
