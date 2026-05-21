using CustomerForms.Core.Dtos;
using CustomerForms.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerForms.Core.Interfaces.Services
{
    public interface IJWTService
    {
        string GenerateToken(AppUserDto users);
    }
}
