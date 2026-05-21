using CustomerForms.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerForms.Core.Interfaces.Managers
{
    public interface IEmailManager
    {
        Task<bool> SendLoginCode(AppUserDto user, string code, string subject);
    }
}
