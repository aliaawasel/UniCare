using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using UniCare.Application.Interfaces;

namespace UniCare.Application.Services
{
    public class NotificationService : INotificationService
    {
        public async Task SendNotificationToUserAsync(string userId, string title, string message)
        {
            var payload = new
            {
                app_id = "feaf0502-d2c1-42ac-ac1d-b794909d6c84",
                headings = new { en = title },
                contents = new { en = message },
                include_external_user_ids = new string[] { userId } // يرسل لكل الأجهزة المرتبطة بهذا اليوزر
            };

            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", "os_v2_app_72xqkawsyfbkzla5w6kjbhlmqqxq3zamt2huznfrhffy2ff2p2mejtdfigfvho7k2gpysjtkkxdlad6syurvqh44wmfosdfi7rl3ati");

            var response = await client.PostAsJsonAsync("https://onesignal.com/api/v1/notifications", payload);
            response.EnsureSuccessStatusCode();
        }

    }

}
