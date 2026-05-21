using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomerForms.Core.Models;

namespace CustomerForms.Core.DTOs
{
    public class UserApprovalLocationDto:BaseModel<long>
    {
        public string UserId { get; set; }
        public long IVMSLocationId { get; set; }
        public AppUserDto User { get; set; }

        public string IVMSLocationName { get; set; }



    }
}
