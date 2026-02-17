using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniCare.Application.Dtos
{
    public class LogDto
    {
        public int? Id { get; set; }
        public string? ChangedByUserName { get; set; }
        public DateTime? ChangedAt { get; set; }
        public string? ProblemDescription { get; set; }
        public string? SerialNumber { get; set; }
        public string? Status { get; set; }
        public string? CreatedUserName { get; set; }
        public string? CreatedUserCode { get; set; }
        public string? StatusName { get; set; }

    }
}
