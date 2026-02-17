using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Domain.Enums;

namespace UniCare.Domain.Entities
{
    public class MaintenanceRequest
    {
        public int Id { get; set; }
        public string ProblemDescription { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
        public int? CustomerAddressId { get; set; }
        public CustomerAddress CustomerAddress { get; set; }
        public int DeviceId { get; set; }
        public Device Device { get; set; }
        public MaintenanceRequestStatus Status { get; set; } = MaintenanceRequestStatus.CustomerInitiatetherequest;
        public ICollection<MaintenanceRequestImage> MaintenanceRequestImages { get; set; }


    }
}
