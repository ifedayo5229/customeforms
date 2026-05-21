using CustomerForms.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerForms.Core.DTOs
{
    public class ApprovalDto:BaseModel<long>
    {

        public string ApprovedByUserId { get; set; }
        public string Designation { get; set; }
        public string ApproverName { get; set; }
        public DateTime DateOfApproval { get; set; }
        public long QueryID { get; set; }
        public string Message { get; set; }
        public string ApprovedBy { get; set; }
        public string Recommendation { get; set; }
        public int Priority { get; set; }
    }
}
