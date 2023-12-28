using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IUtilityFinancialYear_DL
    {
        Task<UtilityFinancialYear> CreateUtilityFinancialYear(UtilityFinancialYear utilityFinancialYear);
        List<UtilityFinancialYear> UtilityFinancialYearList();
        Task<UtilityFinancialYear> UtilityFinancialYearById(Guid guidUtilityFinancialYearId);

        Task<UtilityFinancialYear> UtilityFinancialYearUpdate(UtilityFinancialYear utilityFinancialYear);

        Task<bool> DeleteUtilityFinancialYear(Guid guidUtilityFinancialYearId);
    }
}
