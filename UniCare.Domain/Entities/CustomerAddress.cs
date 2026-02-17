using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCare.Domain.Entities
{
    public class CustomerAddress
    {
        public int Id { get; set; }
        public string Governorate { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Street { get; set; } = null!;
        public string Location { get; set; }
        public string CustomerId { get; set; }
        public bool IsDeleted { get; set; } = false;
        public ApplicationUser Customer { get; set; }

    }
}
