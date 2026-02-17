using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCareApp.Shared.Dtos
{
    public class CustomerAddressDto
    {
        public int? Id { get; set; }
        public string Governorate { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Street { get; set; } = null!;
        public string Location { get; set; }
        public string DisplayName =>
      $"{Governorate} - {City} - {Street}";
    }
}
