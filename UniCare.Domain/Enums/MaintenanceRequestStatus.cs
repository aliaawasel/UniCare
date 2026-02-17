using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCare.Domain.Enums
{
    public enum MaintenanceRequestStatus
    {
        [Display(Name = "Customer Initiated the Request")]
        CustomerInitiatetherequest = 0,

        [Display(Name = "Pickup UP")]
        PickupUP = 1,

        [Display(Name = "Delivered To Service Center")]
        DeliveredToServiceCenter = 2,

        [Display(Name = "Repaired")]
        Repaired = 3,

        [Display(Name = "Replaced")]
        Replaced = 4,

        [Display(Name = "Rejected")]
        Rejected = 5,
        [Display(Name = "Dispatched")]
        Dispatched = 6,
        [Display(Name = "DeliveredAndReceived")]
        DeliveredAndReceived = 7
    }

}
