using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCare.Domain.Entities
{
    public class MaintenanceRequestImage
    {
        public int Id { get; set; }
        public int MaintenanceRequestId { get; set; }
        public MaintenanceRequest MaintenanceRequest { get; set; }
        public string ImageUrl { get; set; }
    }
}
