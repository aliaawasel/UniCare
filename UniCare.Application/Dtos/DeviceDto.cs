using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Domain.Entities;

namespace UniCare.Application.Dtos
{
    public class DeviceDto
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string CustomerId { get; set; }
        public bool IsDeleted { get; set; } = false;
        public UserDto Customer { get; set; }

    }
}
