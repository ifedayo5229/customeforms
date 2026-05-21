using CustomerForms.Core.Interfaces.Repositories;
using CustomerForms.Core.Models;
using CustomerForms.Data.Entities;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerForms.Data.Repositories
{
    public class ServicesRepository : IservicesRepository
    {
        private readonly APPContext dbContext;
        private readonly IDapperContext _dapperContext;
        private readonly ILogger<ServicesRepository> _logger;

        public ServicesRepository(APPContext dbContext, IDapperContext dapperContext, ILogger<ServicesRepository> logger)
        {
            this.dbContext = dbContext;
            _dapperContext = dapperContext;
            _logger = logger;
        }

        public async Task<bool> SyncVendorsAsync()
        {
            var vendors = await GetVendors();
            var existingVendors = await dbContext.Vendors.ToListAsync();

            bool anyChanges = false;

            foreach (var ev in vendors)
            {
                var existing = existingVendors.FirstOrDefault(v => v.VendorSAPNumnber == ev.VendorNumber);

                if (existing == null)
                {
                    dbContext.Vendors.Add(new Vendors
                    {
                        VendorSAPNumnber = ev.VendorNumber,
                        VendorName = ev.VendorName,
                        Address = ev.Street,
                        City = ev.City,
                        PostalCode = "",
                        Country = ev.Region,
                        AccountGroup = ev.AccountGroup,
                        TermsOfPayment = ev.TermsOfPayment,
                        email = ev.Email,
                        CreatedDate = DateTime.Now,
                        CreatedBy = "SystemSync"
                    });

                    anyChanges = true;
                }
                else
                {
                    bool changed = false;
                    if (existing.VendorName != ev.VendorName) { existing.VendorName = ev.VendorName; changed = true; }
                    if (existing.Address != ev.Street) { existing.Address = ev.Street; changed = true; }
                    if (existing.City != ev.City) { existing.City = ev.City; changed = true; }
                    if (existing.Country != ev.Region) { existing.Country = ev.Region; changed = true; }
                    if (existing.AccountGroup != ev.AccountGroup) { existing.AccountGroup = ev.AccountGroup; changed = true; }
                    if (existing.TermsOfPayment != ev.TermsOfPayment) { existing.TermsOfPayment = ev.TermsOfPayment; changed = true; }
                    if (existing.email != ev.Email) { existing.email = ev.Email; changed = true; }

                    if (changed)
                    {
                        existing.ModifiedDate = DateTime.Now;
                        existing.ModifiedBy = "SystemSync";
                        dbContext.Vendors.Update(existing);
                        anyChanges = true;
                    }
                }
            }

            if (anyChanges)
            {
                await dbContext.SaveChangesAsync();
                _logger.LogInformation("Vendor sync completed with changes.");
            }
            else
            {
                _logger.LogInformation("Vendor sync completed with no changes.");
            }

            return true; // ? Indicates method completed successfully
        }
        private async Task<List<VendorModel>> GetVendors()
        {
            string query = "SELECT * FROM Vendors";
            using (var connection = _dapperContext.GetNGInterfaceDbConnection())
            {
                return connection.Query<VendorModel>(query).ToList();
            }
        }
    }
}
