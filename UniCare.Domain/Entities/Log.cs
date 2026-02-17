using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Domain.Enums;

namespace UniCare.Domain.Entities
{
    public class Log
    {
        public int Id { get; set; }
        public int MaintenanceRequestId { get; set; }
        public MaintenanceRequest MaintenanceRequest { get; set; }
        public MaintenanceRequestStatus MaintenanceRequestStatus { get; set; }
        [ForeignKey(nameof(User))]
        public string ChangedByUserId { get; set; }
        public ApplicationUser User { get; set; }

        public DateTime ChangedAt { get; set; }

    }
}
