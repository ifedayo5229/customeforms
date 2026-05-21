using CustomerForms.Core.DTOs;
using CustomerForms.Core.Exceptions;
using CustomerForms.Core.Interfaces.Managers;
using CustomerForms.Core.Interfaces.Repositories;
using CustomerForms.Core.Interfaces.Services;
using CustomerForms.Core.Models;
using CustomerForms.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomerForms.Core.DTOs;
using CustomerForms.Core.Models;

namespace CustomerForms.Core.Interfaces.Managers
{
    public interface IUserManager
    {
        Task<AppUserDto> CreateUser(AppUserDto model);
        Task<Page<AppUserDto>> GetUsers(int pageNumber, int pageSize);
        Task<AppUserDto> Deactivate(string userId);
        Task<AppUserDto> Activate(string userId);
        Task<AppUserDto> Update(AppUserDto model);
        Task<AppUserDto[]> GetAllUsers();
        // Task<AppUserDto[]> GetManagers();
        Task<AppUserDto[]> GetHRBPs();
        Task<AppUserDto[]> FunctionalDirectors();
        Task<UserRoleDto> AssignRoletoUser(string userId, long roleId);
        // Task<int> RemoveUserRole(long Id);
        Task<int> AssignMultipleRolestoUser(string userId, long[] roleId);
        Task<int> RemoveUserRole(string userId, long Id);

        //    Task<AppUserDto[]> GetSharedServicesUsers();
        //    Task<bool> CreateDelegation(DateTime startdate, DateTime enddate, string DOA);
        Task<AppUserDto[]> GetUnitHeads();

        Task<List<AppUserDto>> GetUsersByRole(string roleName);

    }
}
