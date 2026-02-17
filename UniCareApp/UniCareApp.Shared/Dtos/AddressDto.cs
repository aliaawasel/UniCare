using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCareApp.Shared.Dtos
{
    public class AddressDto
    {
        public int? Id { get; set; }
        public string? Governorate { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? Location { get; set; }
        public string DisplayName =>
        $"{Governorate} - {City} - Street: {Street}";
    }

}
