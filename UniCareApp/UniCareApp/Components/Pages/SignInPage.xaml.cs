using OneSignalSDK.DotNet;
using UniCareApp.Resources.Strings;
using UniCareApp.Services;
using UniCareApp.Shared.Interfaces;
using UniCareApp.Shared.Services;

namespace UniCareApp.Components.Pages;

public partial class SignInPage : ContentPage
{
    private readonly ISecureStorageService _secureStorage;
    private readonly AccountApiService _accountService;
    public SignInPage(ISecureStorageService secureStorage, AccountApiService accountService)
    {
        InitializeComponent();
        _secureStorage = secureStorage;
        _accountService = accountService;
        FlowDirection = LocalizationService.CurrentFlowDirection;


    }
    private async void SginIn_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        button.IsEnabled = false;

        try
        {
            var phone = PhoneEntry.Text?.Trim();
            var password = PasswordEntry.Text;

            if (string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(password))
            {
                await DisplayAlert(
                    AppResources.Validation,
                    AppResources.EnterPhoneAndPassword,
                    AppResources.OK);
                return;
            }

            var result = await _accountService.AppLoginAsync(phone, password);

            if (!result.Success)
            {
                await DisplayAlert(
                    AppResources.LoginFailed,
                    result.Message,
                    AppResources.OK);
                return;
            }

            await _secureStorage.SetAsync("auth_token", result.Token!);
            var data = await _secureStorage.GetUserInfoAsync();
            if (!string.IsNullOrEmpty(data.UserId))
                OneSignal.Login(data.UserId);

            var homePage = App.Services.GetRequiredService<AppHomePage>();
            Navigation.InsertPageBefore(homePage, this);
            await Navigation.PopAsync();
        }
        catch (Exception)
        {
            await DisplayAlert(
                AppResources.Error,
                AppResources.SomethingWentWrong,
                AppResources.OK);
        }
        finally
        {
            button.IsEnabled = true;
        }
    }

    private async void ForgotPassword_Tapped(object sender, EventArgs e)
    {

        var sendOtp = App.Services.GetRequiredService<SendOtpPage>();
        Navigation.InsertPageBefore(sendOtp, this);
        await Navigation.PopAsync();

        // TODO: Navigate to ForgotPasswordPage
    }
    private async void GoToignUp_Tapped(object sender, EventArgs e)
    {
        var registerPage = App.Services.GetRequiredService<RegisterationPage>();
        Navigation.InsertPageBefore(registerPage, this);
        await Navigation.PopAsync();

    }
    private void ReloadPage()
    {
        Application.Current.MainPage = new NavigationPage(
            App.Services.GetRequiredService<SignInPage>()
        );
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
    private async void OpenLanguageMenuAsync(object sender, EventArgs e)
    {
        string action = await DisplayActionSheet(
     AppResources.ChooseLanguage,
     AppResources.Close,
     null,
     AppResources.English,
     AppResources.Arabic
 );


        if (action == AppResources.English)
            SetEnglish(sender, e);
        else if (action == AppResources.Arabic)
            SetArabic(sender, e);
    }


}