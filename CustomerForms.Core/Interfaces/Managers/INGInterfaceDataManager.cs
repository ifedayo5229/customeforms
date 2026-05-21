using CustomerForms.Core.DTOs;
using CustomerForms.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerForms.Core.Interfaces.Managers
{
    public interface INGInterfaceDataManager
    {
        Task<bool> GetVendors();


    }

}
