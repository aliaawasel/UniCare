using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using UniCareApp.Shared.Dtos;
using UniCareApp.Shared.Interfaces;
using static System.Net.WebRequestMethods;

namespace UniCareApp.Shared.Services
{

    public class SettingsApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ISecureStorageService _secureStorage;

        public SettingsApiService(HttpClient httpClient, ISecureStorageService secureStorage)
        {
            _httpClient = httpClient;
            _secureStorage = secureStorage;
        }
        private async Task AddAuthorizationHeaderAsync()
        {
            var token = await _secureStorage.GetAsync("auth_token"); // ✅ نفس الاسم زي اللوجن
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }
        public async Task<SettingsDto> GetSettingsAsync()
        {
            await AddAuthorizationHeaderAsync();

            var response = await _httpClient.GetFromJsonAsync<SettingsDto>("api/settings");
            return response ?? new SettingsDto { MaintinanceImagesNum = 5 };
        }

        public async Task<SettingsDto> UpdateSettingsAsync(SettingsDto VM)
        {
            var response = await _httpClient.PutAsJsonAsync("api/settings", VM);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<SettingsDto>() ?? VM;
        }
    }

}
