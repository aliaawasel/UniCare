
using Microsoft.Maui.Storage;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using UniCareApp.Shared.Dtos;
using UniCareApp.Shared.Interfaces;

namespace UniCareApp.Shared.Services
{
    public class MaintenanceRequestApiService
    {
        private readonly HttpClient _http;
        private readonly ISecureStorageService _secureStorage;

        public MaintenanceRequestApiService(HttpClient http, ISecureStorageService secureStorage)
        {
            _http = http;
            _secureStorage = secureStorage;
        }

        private async Task AddAuthorizationHeaderAsync()
        {
            var token = await _secureStorage.GetAsync("auth_token"); // ✅ نفس الاسم زي اللوجن
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }
        public async Task<List<MaintenanceRequestDTO>?> GetAllRequestsAsync()
        {
            try
            {
                await AddAuthorizationHeaderAsync();
                return await _http.GetFromJsonAsync<List<MaintenanceRequestDTO>>("api/MaintenanceRequest/GetAllRequests");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in GetAllRequestsAsync: {ex.Message}");
                return new List<MaintenanceRequestDTO>();
            }
        }

        // ✅ Get my requests (Normal User)
        public async Task<List<MaintenanceRequestDTO>?> GetMyRequestsAsync()
        {
            try
            {
                await AddAuthorizationHeaderAsync();
                return await _http.GetFromJsonAsync<List<MaintenanceRequestDTO>>("api/MaintenanceRequest/GetMyRequests");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in GetMyRequestsAsync: {ex.Message}");
                return new List<MaintenanceRequestDTO>();
            }
        }
        public async Task<HttpResponseMessage> SaveRequestAsync(
            MaintenanceRequestDTO request,
            List<FileResult> images)
        {
            await AddAuthorizationHeaderAsync();

            using var form = new MultipartFormDataContent();

            // 1) JSON request كنص
            var json = JsonSerializer.Serialize(request);
            form.Add(new StringContent(json), "Request");

            // 2) الصور (اختيارية تمامًا)
            if (images != null && images.Any())
            {
                foreach (var img in images)
                {
                    var stream = await img.OpenReadAsync();
                    var content = new StreamContent(stream);
                    content.Headers.ContentType =
                        new MediaTypeHeaderValue("image/jpeg");

                    form.Add(content, "Images", img.FileName);
                }
            }

            return await _http.PostAsync("api/MaintenanceRequest/Save", form);
        }
        public async Task<HttpResponseMessage> UpdateStatus(int? selectedRequestId, int? selectedStatusId)
        {
            await AddAuthorizationHeaderAsync();
            return await _http.PutAsJsonAsync(
                $"api/MaintenanceRequest/UpdateStatus/{selectedRequestId}",
                selectedStatusId
            );
        }

        public async Task<HttpResponseMessage> DeleteRequestAsync(int? id)
        {
            await AddAuthorizationHeaderAsync();
            return await _http.DeleteAsync($"api/MaintenanceRequest/Delete/{id}");
        }


        public async Task<List<LogDto>?> GetRequestHistoryAsync(int requestId)
        {
            await AddAuthorizationHeaderAsync();
            return await _http.GetFromJsonAsync<List<LogDto>>($"api/MaintenanceRequest/GetRequestHistory/{requestId}");
        }
        public async Task<MaintenanceRequestDTO?> GetAsync(int id)
        {
            await AddAuthorizationHeaderAsync();
            return await _http.GetFromJsonAsync<MaintenanceRequestDTO>($"api/MaintenanceRequest/{id}");
        }
    }
}
