using CustomerForms.Core.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CustomerForms.Core.DTOs
{
    public class VendorsDto : BaseModel<long>
    {
        public string  VendorSAPNumnber { get; set; }
        public string  VendorName { get; set; }
        public string  Address { get; set; }
        public string  City { get; set; }
        public string  PostalCode { get; set; }
        public string  Country { get; set; }
        public string  AccountGroup { get; set; }
        public string  TermsOfPayment { get; set; }
        public string  email { get; set; }
        
    }
}
