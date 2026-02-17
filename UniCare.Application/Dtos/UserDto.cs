using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace UniCare.Application.Dtos
{
    public class UserDto
    {
        public string? Id { get; set; }
        public int UserCode { get; set; }
        public string? UserName { get; set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ShopName { get; set; }

        public string? RoleName { get; set; }
        public bool? IsDeleted { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }

}
