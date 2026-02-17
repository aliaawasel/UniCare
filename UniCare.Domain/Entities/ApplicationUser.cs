using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCare.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public int? UserCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public bool IsDeleted { get; set; } = false;
        public string? PhoneNumber { get; set; }
        public string? WhatsAppNumber { get; set; }

        public ICollection<Device> Devices { get; set; }
        public ICollection<CustomerAddress> CustomerAddresses { get; set; }
    }

}
