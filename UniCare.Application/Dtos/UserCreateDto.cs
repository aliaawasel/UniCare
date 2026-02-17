using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCare.Application.Dtos
{
    public class UserCreateDto : UserDto
    {
        public string? Password { get; set; }
        public List<string>? Permissions { get; set; }

    }
}
