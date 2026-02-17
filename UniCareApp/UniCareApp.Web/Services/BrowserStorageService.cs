using Microsoft.JSInterop;
using UniCareApp.Shared.Interfaces;

namespace UniCareApp.Web.Services
{
    public class BrowserStorageService : ISecureStorageService
    {
        private readonly IJSRuntime _js;

        public BrowserStorageService(IJSRuntime js)
        {
            _js = js;
        }

        public async Task SetAsync(string key, string value)
        {
            await _js.InvokeVoidAsync("localStorage.setItem", key, value);
        }

        public async Task<string> GetAsync(string key)
        {
            return await _js.InvokeAsync<string>("localStorage.getItem", key);
        }

        public async void Remove(string key)
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", key);
        }

        Task<(string UserName, string ShopName, string UserId)> ISecureStorageService.GetUserInfoAsync()
        {
            throw new NotImplementedException();
        }
    }
}
