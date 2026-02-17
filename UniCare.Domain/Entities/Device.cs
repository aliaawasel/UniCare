using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCare.Domain.Entities
{
    public class Device
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string CustomerId { get; set; }
        public ApplicationUser Customer { get; set; }
        public bool IsDeleted { get; set; } = false;
        public ICollection<MaintenanceRequest> MaintenanceRequests { get; set; }

    }
}
