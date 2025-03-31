using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Data
{
    public class TenantProvider : ITenantProvider
    {
        private static readonly AsyncLocal<string> _currentTenant = new();

        public string GetCurrentTenantSchema()
        {
            return _currentTenant.Value ?? "dbo"; // Default to 'public' schema if no tenant is set
        }

        public void SetCurrentTenant(string tenant)
        {
            _currentTenant.Value = tenant;
        }
    }
}
