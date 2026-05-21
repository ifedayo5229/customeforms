using CustomerForms.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerForms.Core.DTOs
{
    public class VendorsCategoryDto : BaseModel<long>
    {
        public string Name { get; set; }
    }
}
