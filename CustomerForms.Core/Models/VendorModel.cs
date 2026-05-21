using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerForms.Core.Models
{
    public class VendorModel
    {
        public long Id { get; set; }
        public string VendorNumber { get; set; }
        public string VendorName { get; set; }
        public string VendorOldName { get; set; }
        public string Blocked { get; set; }
        public string Street { get; set; }
        public string Email { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string PhoneNumber1 { get; set; }
        public string PhoneNumber2 { get; set; }
        public string AccountGroup { get; set; }
        public string TermsOfPayment { get; set; }

        public DateTime Created_at { get; set; }
        public DateTime Updated_at { get; set; }
    }
}
