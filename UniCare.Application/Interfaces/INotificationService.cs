using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCare.Application.Interfaces
{
    public interface INotificationService
    {
        Task SendNotificationToUserAsync(string userId, string title, string message);

    }
}
