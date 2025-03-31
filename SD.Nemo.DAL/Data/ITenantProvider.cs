using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Data
{
    public interface ITenantProvider
    {
        string GetCurrentTenantSchema();
        void SetCurrentTenant(string tenant);
    }
}
