using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerForms.Data.Entities
{
    public class VendorsCategory : Entity<long>
    {
        public string Name { get; set; }
    }
}
