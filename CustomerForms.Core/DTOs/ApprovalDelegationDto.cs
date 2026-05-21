using CustomerForms.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerForms.Core.DTOs
{
    public class ApprovalDelegationDto : BaseModel<long>
    {
        public string UserEmail { get; set; }
        public DateTime AwayStartDate { get; set; }
        public DateTime AwayEndate { get; set; }
        public string DOA { get; set; }
        public string DOASetBy { get; set; }
        public DateTime CloseDate { get; set; }
        public string Status { get; set; }
    }
}
