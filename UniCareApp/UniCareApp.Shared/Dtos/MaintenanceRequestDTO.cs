using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCareApp.Shared.Dtos
{
    public class MaintenanceRequestDTO
    {
        public int? Id { get; set; }
        public string ProblemDescription { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
        public int? DeviceId { get; set; }
        public DeviceDto Device { get; set; }
        public int? Status { get; set; }
        public string? CreatedUserId { get; set; }
        public string? ChangedByUserId { get; set; }
        public string? StatusName { get; set; }
        public List<string>? Images { get; set; } = new(); // روابط الصور

        public int? CustomerAddressId { get; set; }

    }
}
