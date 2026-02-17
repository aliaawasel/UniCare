using Microsoft.Maui.Controls;
using UniCareApp.Shared.Dtos;
using UniCareApp.Shared.Interfaces;
using UniCareApp.Shared.Services;

namespace UniCareApp.Components.Pages
{

    public partial class RegisterationPage : ContentPage
    {
        private readonly ISecureStorageService _secureStorage;
        private readonly AccountApiService _accountService;
        public RegisterationPage(ISecureStorageService secureStorage, AccountApiService accountService)
        {
            InitializeComponent();
            _secureStorage = secureStorage;
            _accountService = accountService;
        }


        private async void Register_Clicked(object sender, EventArgs e)
        {
            var phone = PhoneEntry.Text?.Trim();
            var email = EmailEntry.Text?.Trim();
            var password = PasswordEntry.Text;

            if (string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert(" ‰»ÌÂ", "„‰ ›÷·ﬂ «„·√ ﬂ· «·»Ì«‰« ", "Õ”‰«");
                return;
            }

            try
            {
                var request = new RegisterDto
                {
                    PhoneNumber = phone,
                    Email = email,
                    Password = password
                };

                var result = await _accountService.RegisterAsync(request);

                if (result.Success)
                {
                    await DisplayAlert("‰Ã«Õ", " „ ≈‰‘«¡ «·Õ”«» »‰Ã«Õ", "„ «»⁄…");

                    //  ÕÊÌ· ⁄·Ï ’›Õ… Login
                    await Navigation.PushAsync(
                        new SignInPage(_secureStorage, _accountService));
                }
                else
                {
                    await DisplayAlert("Œÿ√", "›‘· ≈‰‘«¡ «·Õ”«»", "Õ”‰«");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Œÿ√", ex.Message, "Õ”‰«");
            }
        }

        private async void GoToLogin_Tapped(object sender, EventArgs e)
        {
            var SignInPage = new SignInPage(_secureStorage, _accountService);
            Navigation.InsertPageBefore(SignInPage, this);
            await Navigation.PopAsync();
        }

    }
}