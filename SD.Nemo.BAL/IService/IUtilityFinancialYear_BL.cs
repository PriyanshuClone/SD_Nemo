using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IUtilityFinancialYear_BL
    {

        Task<UtilityFinancialYearResponse> CreateUtilityFinancialYear(UtilityFinancialYearDto UserForUtilityFinancialYearDto);

        List<UtilityFinancialYearDto> UtilityFinancialYearList();

        Task<UtilityFinancialYearDto> UtilityFinancialYearById(Guid guidUtilityFinancialYearId);

        Task<UtilityFinancialYearResponse> UtilityFinancialYearUpdate(UtilityFinancialYearDto UserForUtilityFinancialYearDto);

        Task<bool> DeleteUtilityFinancialYear(Guid guidUtilityFinancialYearId);

    }
}
