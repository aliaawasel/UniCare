using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCare.Application.Dtos
{
    public class ResetPasswordPhoneDto
    {
        public string PhoneNumber { get; set; }
        public string NewPassword { get; set; }
    }

}
