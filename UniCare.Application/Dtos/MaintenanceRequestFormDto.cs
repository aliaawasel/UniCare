using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCare.Application.Dtos
{
    public class MaintenanceRequestFormDto
    {
        public string Request { get; set; }  // JSON string
        public List<IFormFile>? Images { get; set; }
    }
}
