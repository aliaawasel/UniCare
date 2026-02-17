using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCareApp.Shared.Interfaces
{
    public interface ISecureStorageService
    {
        Task SetAsync(string key, string value);
        Task<string> GetAsync(string key);
        void Remove(string key);
        Task<(string UserName, string ShopName, string UserId)> GetUserInfoAsync();

    }
}
