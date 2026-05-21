using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerForms.Data.Entities
{
    public class Location : Entity<long>
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
