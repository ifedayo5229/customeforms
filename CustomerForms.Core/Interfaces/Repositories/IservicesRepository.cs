using CustomerForms.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerForms.Core.Interfaces.Repositories
{
    public  interface IservicesRepository
    {
        Task<bool> SyncVendorsAsync();
       
    }
}
