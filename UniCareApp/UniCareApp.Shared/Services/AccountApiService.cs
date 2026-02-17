using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using UniCareApp.Shared.Dtos;
using UniCareApp.Shared.Interfaces;

namespace UniCareApp.Shared.Services;

public class AccountApiService
{
    private readonly HttpClient _http;
    private readonly ISecureStorageService _secureStorage;
    private readonly CustomAuthStateProvider _authStateProvider;

    public AccountApiService(
        HttpClient http,
        ISecureStorageService secureStorage,
        CustomAuthStateProvider authStateProvider)
    {
        _http = http;
        _secureStorage = secureStorage;
        _authStateProvider = authStateProvider;
    }
    private async Task AddAuthorizationHeaderAsync()
    {
        var token = await _secureStorage.GetAsync("auth_token"); // ✅ نفس الاسم زي اللوجن
        if (!string.IsNullOrEmpty(token))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }
    // =========================
    // LOGIN (Username + Password)
    // =========================
    public async Task<(bool Success, string? Token, string? Error)>
        LoginAsync(AppLoginDto model)
    {
        var response = await _http.PostAsJsonAsync("api/Account/login", model);

        if (!response.IsSuccessStatusCode)
            return (false, null, "Invalid username or password");

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var token = json.GetProperty("token").GetString();

        if (string.IsNullOrEmpty(token))
            return (false, null, "Token not returned");

        await SaveTokenAsync(token);
        return (true, token, null);
    }

    // =========================
    // SEND OTP
    // =========================
    public async Task<(bool Success, string Message)>
        SendOtpAsync(string phoneNumber)
    {
        var response = await _http.PostAsJsonAsync(
            "api/Account/send",
            new { PhoneNumber = phoneNumber });

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();

        return (
            json.GetProperty("success").GetBoolean(),
            json.GetProperty("message").GetString() ?? "Unknown error"
        );
    }

    // =========================
    // App LOGIN
    // =========================
    public async Task<(bool Success, string? Token, string Message)>
     AppLoginAsync(string phone, string password)
    {
        var response = await _http.PostAsJsonAsync(
            "api/Account/AppLogin",
            new
            {
                PhoneNumber = phone,
                Password = password
            });

        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadFromJsonAsync<JsonElement>();
            return (
                false,
                null,
                err.TryGetProperty("message", out var msg)
                    ? msg.GetString()!
                    : "Login failed"
            );
        }

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var token = json.GetProperty("token").GetString();

        await SaveTokenAsync(token!);

        return (true, token, "Login success");
    }

    // =========================
    // REGISTER
    // =========================
    public async Task<(bool Success, string Message)> RegisterAsync(RegisterDto model)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/Account/register", model);
            var content = await response.Content.ReadAsStringAsync();

            // لو غير ناجح
            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    var errorJson = JsonDocument.Parse(content).RootElement;
                    var errorMessage = errorJson.TryGetProperty("message", out var msg)
                        ? msg.GetString()
                        : "Registration failed";
                    return (false, errorMessage!);
                }
                catch
                {
                    return (false, content);
                }
            }

            // Parse النجاح
            var json = JsonDocument.Parse(content).RootElement;
            var success = json.GetProperty("success").GetBoolean();
            var successMessage = json.GetProperty("message").GetString() ?? "Registration failed";

            return (success, successMessage);
        }
        catch (Exception ex)
        {
            return (false, $"Exception: {ex.Message}");
        }
    }

    // =========================
    // VERIFY REGISTRATION OTP
    // =========================
    public async Task<(bool Success, string Message)>
        VerifyRegistrationOtpAsync(string phone, string otp)
    {
        var response = await _http.PostAsJsonAsync(
            "api/Account/verify-registration-otp",
            new { PhoneNumber = phone, OTP = otp });

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();

        return (
            json.GetProperty("success").GetBoolean(),
            json.GetProperty("message").GetString() ?? "Verification failed"
        );
    }

    // =========================
    // FORGOT PASSWORD
    // =========================
    public async Task<(bool Success, string Message)>
        ForgotPasswordAsync(string phone)
    {
        var response = await _http.PostAsJsonAsync(
            "api/Account/forgot-password",
            new { PhoneNumber = phone });

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();

        return (
            json.GetProperty("success").GetBoolean(),
            json.GetProperty("message").GetString() ?? "Failed"
        );
    }

    // =========================
    // RESET PASSWORD
    // =========================

    public async Task<(bool Success, string Message)>
    ResetPasswordAsync(ResetPasswordPhoneDto model)
    {
        var response = await _http.PostAsJsonAsync(
            "api/Account/reset-password",
            new
            {
                PhoneNumber = model.PhoneNumber,
                NewPassword = model.NewPassword
            });

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();

        return (
            json.GetProperty("success").GetBoolean(),
            json.GetProperty("message").GetString() ?? "Failed"
        );
    }
    // =========================
    // UPDATE CONTACT INFO
    // =========================
    public async Task<(bool Success, string Message)>
        UpdateContactInfoAsync(ContactInfoDto model)
    {
        await AddAuthorizationHeaderAsync();

        var response = await _http.PutAsJsonAsync(
            "api/Account/update-contact-info",
            model);

        if (!response.IsSuccessStatusCode)
        {
            try
            {
                var err = await response.Content.ReadFromJsonAsync<JsonElement>();
                return (
                    false,
                    err.TryGetProperty("message", out var msg)
                        ? msg.GetString()!
                        : "Update failed"
                );
            }
            catch
            {
                return (false, "Update failed");
            }
        }

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();

        return (
            json.GetProperty("success").GetBoolean(),
            json.GetProperty("message").GetString() ?? "Updated successfully"
        );
    }

    public async Task<ContactInfoDto?> GetProfileAsync()
    {
        await AddAuthorizationHeaderAsync();

        var response = await _http.GetAsync("api/Account/profile");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<ContactInfoDto>();
    }
    // =========================
    // TOKEN HELPERS
    // =========================
    private async Task SaveTokenAsync(string token)
    {
        await _secureStorage.SetAsync("auth_token", token);
        _authStateProvider.NotifyUserAuthentication(token);
        _http.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }

    public async Task LogoutAsync()
    {
        _secureStorage.Remove("auth_token");
        _http.DefaultRequestHeaders.Authorization = null;
        _authStateProvider.NotifyUserLogout();
    }
}
