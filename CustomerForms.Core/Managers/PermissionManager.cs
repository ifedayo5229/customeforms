using CustomerForms.Core.Dtos;
using CustomerForms.Core.DTOs;
using CustomerForms.Core.Interfaces.Managers;
using CustomerForms.Core.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerForms.Core.Managers
{
    public class PermissionManager : IPermissionManager
    {
        private readonly IPermissionRepository permissionRepository;
        public PermissionManager(IPermissionRepository permissionRepository)
        {
            this.permissionRepository = permissionRepository;
        }

        public async Task<PermissionDto[]> GetPermissions()
        {
            return await permissionRepository.GetPermissions();
        }
    }
}
