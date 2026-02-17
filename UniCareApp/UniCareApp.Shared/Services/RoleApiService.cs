using System.Net.Http.Headers;
using System.Net.Http.Json;
using UniCareApp.Shared.Dtos;
using UniCareApp.Shared.Interfaces;
namespace UniCareApp.Shared.Services
{
    public class RoleApiService
    {
        private readonly HttpClient _http;
        private readonly ISecureStorageService _secureStorage;

        public RoleApiService(HttpClient http, ISecureStorageService secureStorage)
        {
            _http = http;
            // لو في MAUI Hybrid، لازم BaseAddress يتحط
            //if (_http.BaseAddress == null)
            //    _http.BaseAddress = new Uri("https://localhost:5131/"); // عدلي حسب البورت بتاع API
            _secureStorage = secureStorage;
        }
        private async Task AddAuthorizationHeaderAsync()
        {
            var token = await _secureStorage.GetAsync("auth_token");
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }
        public async Task<List<RoleDto>> GetAllAsync()
        {
            await AddAuthorizationHeaderAsync();
            return await _http.GetFromJsonAsync<List<RoleDto>>("api/Roles") ?? new List<RoleDto>();
        }
        public async Task<RoleDto?> GetByIdAsync(string id)
        {
            await AddAuthorizationHeaderAsync();

            return await _http.GetFromJsonAsync<RoleDto>($"api/Roles/{id}");

        }

        public async Task<bool> CreateAsync(RoleDto model)
        {
            await AddAuthorizationHeaderAsync();

            var res = await _http.PostAsJsonAsync("api/Roles", model);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAsync(RoleDto model)
        {
            await AddAuthorizationHeaderAsync();

            var res = await _http.PutAsJsonAsync($"api/Roles/{model.Id}", model);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            await AddAuthorizationHeaderAsync();

            var res = await _http.DeleteAsync($"api/Roles/{id}");
            return res.IsSuccessStatusCode;
        }
    }
}