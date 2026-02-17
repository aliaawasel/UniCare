using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using UniCareApp.Shared.Dtos;
using UniCareApp.Shared.Interfaces;

namespace UniCare.Shared.Services
{
    public class UserApiService
    {
        private readonly HttpClient _http;
        private readonly ISecureStorageService _secureStorage;

        public UserApiService(HttpClient http, ISecureStorageService secureStorage)
        {
            _http = http;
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
        public async Task<List<UserDto>> GetAllAsync()
        {
            await AddAuthorizationHeaderAsync();

            var response = await _http.GetAsync("api/Users");

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                // مش مسجل دخول
                return new List<UserDto>();
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                // مش Admin
                return new List<UserDto>();
            }

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<UserDto>>()
                   ?? new List<UserDto>();
        }


        public async Task<HttpResponseMessage> DeleteAsync(string id)
        {
            await AddAuthorizationHeaderAsync();
            return await _http.DeleteAsync($"api/Users/{id}");
        }
        public async Task<List<UserDto>> GetRolesAsync()
        {
            await AddAuthorizationHeaderAsync();
            return await _http.GetFromJsonAsync<List<UserDto>>("api/Roles") ?? [];
        }

        public async Task<List<string>> GetPermissionsAsync()
        {
            await AddAuthorizationHeaderAsync();
            return await _http.GetFromJsonAsync<List<string>>("api/Permissions/GetAll") ?? [];
        }

        public async Task<UserCreateDto?> GetByIdAsync(string id)
        {
            await AddAuthorizationHeaderAsync();
            return await _http.GetFromJsonAsync<UserCreateDto>($"api/Users/{id}");
        }

        //public async Task<HttpResponseMessage> AddAsync(UserCreateVM model)
        //{
        //    await AddAuthorizationHeaderAsync();
        //    return await _http.PostAsJsonAsync("api/Users", model);
        //}

        //public async Task<HttpResponseMessage> UpdateAsync(UserCreateVM model)
        //{
        //    await AddAuthorizationHeaderAsync();
        //    return await _http.PutAsJsonAsync($"api/Users/{model.Id}", model);
        //}
        //public async Task<HttpResponseMessage> UpdateUserPasswordOrRoleAsync(UserCreateVM model)
        //{
        //    await AddAuthorizationHeaderAsync();
        //    return await _http.PutAsJsonAsync("api/Users/update-password", model);

        //}

    }
}
