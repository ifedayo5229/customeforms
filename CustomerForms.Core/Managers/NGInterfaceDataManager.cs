using CustomerForms.Core.DTOs;
using CustomerForms.Core.Interfaces.Managers;
using CustomerForms.Core.Interfaces.Repositories;
using CustomerForms.Core.Models;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace CustomerForms.Core.Managers
{
    public class NGInterfaceDataManager : INGInterfaceDataManager
    {
        private readonly IDapperContext _dapperContext;
        private readonly IservicesRepository iservicesRepository;
        public NGInterfaceDataManager(IDapperContext dapperContext, IservicesRepository iservicesRepository)
        {
            this._dapperContext = dapperContext;
            this.iservicesRepository = iservicesRepository;

        }

        public async Task<bool> GetVendors()
        {
            return await  iservicesRepository.SyncVendorsAsync();
        }
    }
}
