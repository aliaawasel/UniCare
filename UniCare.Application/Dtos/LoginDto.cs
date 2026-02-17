using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCare.Application.Dtos
{
    public class LoginDto
    {
        public string? UserName { get; set; }
        [Required(ErrorMessage = "Password is required")]
        [MinLength(5, ErrorMessage = "Min Character of Password is 5 Character")]
        public string? Password { get; set; }


        public bool RememberMe { get; set; } = true;
    }
}
