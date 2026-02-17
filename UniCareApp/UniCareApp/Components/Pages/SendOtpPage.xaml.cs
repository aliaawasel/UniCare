using UniCareApp.Shared.Dtos;
using UniCareApp.Shared.Interfaces;
using UniCareApp.Shared.Services;

namespace UniCareApp.Components.Pages;

public partial class SendOtpPage : ContentPage
{
    private readonly ISecureStorageService _secureStorage;
    private readonly AccountApiService _accountService;

    private string _phone = string.Empty;

    public SendOtpPage(AccountApiService accountService)
    {
        InitializeComponent();
        _accountService = accountService;
    }
    private async void SendOtp_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(PhoneEntry.Text))
        {
            await DisplayAlert("Error", "Please enter phone number", "OK");
            return;
        }

        _phone = PhoneEntry.Text.Trim();

        var result = await _accountService.SendOtpAsync(_phone);

        if (!result.Success)
        {
            await DisplayAlert("Error", result.Message, "OK");
            return;
        }

        // ? ≈ŸÂ«— OTP
        PhoneStack.IsVisible = false;
        OtpStack.IsVisible = true;
        OtpMsgLabel.Text = string.Empty;

        Otp0.Focus();
    }

    private void Otp_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (sender is Entry entry && e.NewTextValue?.Length == 1)
        {
            int index = int.Parse(entry.StyleId);

            if (index < 4)
            {
                this.FindByName<Entry>($"Otp{index + 1}")?.Focus();
            }
        }
    }
    private async void ValidateOtp_Clicked(object sender, EventArgs e)
    {
        var otp = $"{Otp0.Text}{Otp1.Text}{Otp2.Text}{Otp3.Text}{Otp4.Text}";

        if (otp.Length < 5)
        {
            OtpMsgLabel.Text = "Please enter full OTP";
            return;
        }

        var result = await _accountService.VerifyRegistrationOtpAsync(_phone, otp);

        //if (!result.Success)
        //{
        //    OtpMsgLabel.Text = result.Message;
        //    return;
        //}

        // ? OTP ’ÕÌÕ ? «› Õ «·»«”Ê—œ
        OtpStack.IsVisible = false;
        PasswordStack.IsVisible = true;
    }
    private async void ResendOtp_Clicked(object sender, EventArgs e)
    {
        var result = await _accountService.SendOtpAsync(_phone);

        if (!result.Success)
        {
            await DisplayAlert("Error", result.Message, "OK");
            return;
        }

        await DisplayAlert("OTP", "OTP resent successfully", "OK");
    }

    private async void SavePassword_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NewPasswordEntry.Text) ||
            string.IsNullOrWhiteSpace(ConfirmPasswordEntry.Text))
        {
            PasswordMsgLabel.Text = "Please enter password";
            return;
        }

        if (NewPasswordEntry.Text != ConfirmPasswordEntry.Text)
        {
            PasswordMsgLabel.Text = "Passwords do not match";
            return;
        }

        var model = new ResetPasswordPhoneDto
        {
            PhoneNumber = _phone,
            NewPassword = NewPasswordEntry.Text
        };

        var result = await _accountService.ResetPasswordAsync(model);

        if (!result.Success)
        {
            PasswordMsgLabel.Text = result.Message;
            return;
        }

        await DisplayAlert("Success", "Password updated successfully", "OK");

        var SignInPage = new SignInPage(_secureStorage, _accountService);
        Navigation.InsertPageBefore(SignInPage, this);
        await Navigation.PopAsync();
    }


}