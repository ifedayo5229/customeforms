using CustomerForms.Core.Interfaces.Managers;
using CustomerForms.Core.Interfaces.Repositories;
using CustomerForms.Core.Interfaces.Services;
using CustomerForms.Core.Managers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CustomerForms.Infrastructure.Jobs
{
    public class VendorsUpdateJob : BackgroundService
    {
        public VendorsUpdateJob(IServiceScopeFactory serviceScopeFactory) : base(serviceScopeFactory)
        {

        }


         protected override string Schedule => "0 */1 * * * *";
        //protected override string Schedule => "0 */10 * * * *";
       // protected override string Schedule => "* */15 * * * *";
        // protected override string Schedule => "0 0 9-18 * * 1-5";
        public override async Task ProcessInScope(IServiceProvider serviceProvider)
        {
            ILoggerService<VendorsUpdateJob> _logger = serviceProvider.GetService<ILoggerService<VendorsUpdateJob>>();
            try
            {
                _logger.LogInformation($"Starting vendor Update Service => {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
                Console.WriteLine($"Starting vendorupdatejob  Jobs => {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
                var driverMgr = serviceProvider.GetService<INGInterfaceDataManager>();
                await driverMgr.GetVendors();

            }
            catch (Exception ex)
            {

                _logger.LogInformation("Error starting");
                _logger.LogError(ex);

            }






        }

       
    }
}
