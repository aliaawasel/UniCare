using Microsoft.AspNetCore.Components.Authorization;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UniCareApp.Shared.Interfaces;

namespace UniCareApp.Shared.Services
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly JwtSecurityTokenHandler _tokenHandler = new();
        private ClaimsPrincipal _anonymous = new(new ClaimsIdentity());
        private readonly ISecureStorageService SecureStorage;
        public CustomAuthStateProvider(ISecureStorageService secureStorage)
        {
            SecureStorage = secureStorage;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                // جرب تقرأ التوكن من SecureStorage
                var token = await SecureStorage.GetAsync("auth_token");

                if (string.IsNullOrWhiteSpace(token))
                    return new AuthenticationState(_anonymous);

                var jwt = _tokenHandler.ReadJwtToken(token);

                // لو التوكن منتهي الصلاحية
                if (jwt.ValidTo < DateTime.UtcNow)
                {
                    await SecureStorage.SetAsync("auth_token", "");
                    return new AuthenticationState(_anonymous);
                }

                var identity = new ClaimsIdentity(jwt.Claims, "jwt");
                var user = new ClaimsPrincipal(identity);
                return new AuthenticationState(user);
            }
            catch
            {
                return new AuthenticationState(_anonymous);
            }
        }

        public void NotifyUserAuthentication(string token)
        {
            var jwt = _tokenHandler.ReadJwtToken(token);
            var identity = new ClaimsIdentity(jwt.Claims, "jwt");
            var user = new ClaimsPrincipal(identity);

            var authState = Task.FromResult(new AuthenticationState(user));
            NotifyAuthenticationStateChanged(authState);
        }

        public void NotifyUserLogout()
        {
            var authState = Task.FromResult(new AuthenticationState(_anonymous));
            NotifyAuthenticationStateChanged(authState);
        }
    }
}
