using CustomerForms.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerForms.Core.DTOs
{
    public class ApprovalTokenDto : BaseModel<long>
    {
        public string TokenId { get; set; }
        public long ContractId { get; set; }
        public long MovementRequestId { get; set; }
        public long ManpowerRequestId { get; set; }
        public string SentTo { get; set; }
        public DateTime DateSent { get; set; }
        public string url { get; set; }
    }
}
