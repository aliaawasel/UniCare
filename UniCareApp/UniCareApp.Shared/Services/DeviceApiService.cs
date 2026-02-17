using System.Net.Http.Headers;
using System.Net.Http.Json;
using UniCareApp.Shared.Dtos;
using UniCareApp.Shared.Interfaces;

namespace UniCareApp.Shared.Services
{
    public class DeviceApiService
    {
        private readonly HttpClient _http;
        private readonly ISecureStorageService _secureStorage;

        public DeviceApiService(HttpClient http, ISecureStorageService secureStorage)
        {
            _http = http;
            _secureStorage = secureStorage;
        }

        // ----------------------
        // Add Authorization Header
        // ----------------------
        private async Task AddAuthorizationHeaderAsync()
        {
            var token = await _secureStorage.GetAsync("auth_token");

            _http.DefaultRequestHeaders.Remove("Authorization");

            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        // ----------------------
        // Get my devices
        // ----------------------
        public async Task<List<DeviceDto>> GetMyDevicesAsync()
        {
            try
            {
                await AddAuthorizationHeaderAsync();
                return await _http
                    .GetFromJsonAsync<List<DeviceDto>>("api/Device/GetMyDevices")
                    ?? new List<DeviceDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ GetMyDevicesAsync: {ex.Message}");
                return new List<DeviceDto>();
            }
        }

        // ----------------------
        // Get all devices (Admin)
        // ----------------------
        public async Task<List<DeviceDto>> GetAllDevicesAsync()
        {
            try
            {
                await AddAuthorizationHeaderAsync();
                return await _http
                    .GetFromJsonAsync<List<DeviceDto>>("api/Device/GetAllDevices")
                    ?? new List<DeviceDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ GetAllDevicesAsync: {ex.Message}");
                return new List<DeviceDto>();
            }
        }

        // ----------------------
        // Get device by id
        // ----------------------
        public async Task<DeviceDto?> GetAsync(int id)
        {
            try
            {
                await AddAuthorizationHeaderAsync();
                return await _http
                    .GetFromJsonAsync<DeviceDto>($"api/Device/{id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ GetAsync: {ex.Message}");
                return null;
            }
        }

        // ----------------------
        // Create / Update device
        // ----------------------
        public async Task<HttpResponseMessage> SaveAsync(DeviceDto dto)
        {
            await AddAuthorizationHeaderAsync();
            return await _http.PostAsJsonAsync("api/Device/Save", dto);
        }
    }
}
