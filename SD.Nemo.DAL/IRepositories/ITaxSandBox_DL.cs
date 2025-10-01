using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ITaxSandBox_DL
    {
        Task SaveRequestAsync(SandBoxAPIRequest request);
        Task SaveResponseAsync(SandBoxAPIResponse response);

        Task<TenantTDSSubscription?> GetByBranchAndMonthAsync(Guid branchId, int month, int year);
        Task InsertAsync(TenantTDSSubscription entity);
        Task UpdateAsync(TenantTDSSubscription entity);
    }
}
