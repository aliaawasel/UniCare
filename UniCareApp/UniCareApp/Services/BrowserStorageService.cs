using Microsoft.JSInterop;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using UniCareApp.Shared.Interfaces;

namespace UniCareApp.Services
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
            await SecureStorage.Default.SetAsync(key, value);
        }
        public async Task<string> GetAsync(string key)
        {
            return await SecureStorage.Default.GetAsync(key);
        }

        public void Remove(string key)
        {
            SecureStorage.Default.Remove(key);
        }
        public async Task<(string UserName, string ShopName, string UserId)> GetUserInfoAsync()
        {
            var token = await GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                return ("", "", "");

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            var claims = jwt.Claims;
            string userId = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value ?? "";
            string userName = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value ?? "";
            string shopName = claims.FirstOrDefault(c => c.Type == ClaimTypes.GivenName)?.Value ?? "";

            return (userName, shopName, userId);
        }
    }
}
