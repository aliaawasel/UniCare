using Microsoft.Maui.Storage;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using UniCareApp.Shared.Dtos;
using UniCareApp.Shared.Interfaces;

namespace UniCareApp.Shared.Services
{
    public class CustomerAddressApiService
    {
        private readonly HttpClient _http;
        private readonly ISecureStorageService _secureStorage;

        public CustomerAddressApiService(HttpClient http, ISecureStorageService secureStorage)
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
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        // ----------------------
        // Get all addresses
        // ----------------------
        public async Task<List<CustomerAddressDto>> GetAllAsync()
        {
            try
            {
                await AddAuthorizationHeaderAsync();
                return await _http.GetFromJsonAsync<List<CustomerAddressDto>>("api/CustomerAddress")
                       ?? new List<CustomerAddressDto>();
            }
            catch
            {
                return new List<CustomerAddressDto>();
            }
        }
        public async Task<List<CustomerAddressDto>> GetUserAddresses(string userId)
        {
            try
            {
                await AddAuthorizationHeaderAsync();
                return await _http.GetFromJsonAsync<List<CustomerAddressDto>>(
                    $"api/CustomerAddress/GetUserAddresses?userId={userId}")
                    ?? new List<CustomerAddressDto>();
            }
            catch
            {
                return new List<CustomerAddressDto>();
            }
        }


        // ----------------------
        // Add new address
        // ----------------------
        public async Task<CustomerAddressDto?> AddAsync(CustomerAddressDto dto)
        {
            try
            {
                await AddAuthorizationHeaderAsync();
                var response = await _http.PostAsJsonAsync("api/CustomerAddress", dto);
                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<CustomerAddressDto>();
            }
            catch
            {
                return null;
            }
        }

        // ----------------------
        // Delete address
        // ----------------------
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                await AddAuthorizationHeaderAsync();
                var response = await _http.DeleteAsync($"api/CustomerAddress/{id}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
