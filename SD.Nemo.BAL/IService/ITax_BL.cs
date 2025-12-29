using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ITax_BL
    {
        //........................................x.............................................x......................................x........................................x........................x
        Task<ProfessionalTaxResponse> CreateTDSStandardDeduction(TDSStandardDeductionDto UserForProfessionalTax);

        List<TDSStandardDeductionDto> TDSStandardDeductionList();

        Task<TDSStandardDeductionDto> TDSStandardDeductionListById(Guid TDSStandardDeductionID);

        Task<ProfessionalTaxResponse> TDSStandardDeductionUpdate(TDSStandardDeductionDto UserForProfessionalTax);
        Task<List<TdsStandardDeductionResponseDto>> GetActiveTdsStandardDeductionsAsync();


        //........................................x.............................................x......................................x........................................x........................x
        Task<ProfessionalTaxResponse> CreateTDSSlabsSetting(TDSSlabsSettingDto UserForProfessionalTax);

        List<TDSSlabsSettingDto> TDSSlabsSettingList();

        Task<TDSSlabsSettingDto> TDSSlabsSettingListById(Guid TDSSlabsSettingID);

        Task<ProfessionalTaxResponse> TDSSlabsSettingUpdate(TDSSlabsSettingDto UserForProfessionalTax);

        Task<List<EmployeeDetailTDSResponseDto>> GetEmployeeSalarySummaryAsync(Guid financialYearId);

        Task<List<TDSCalculationResponseDto>> CalculateTDSAsync(List<EmployeeDetailTDSResponseDto> employees);
        Task<(bool IsSaved, string Message)> SaveBulkTDSAsync(List<EmployeeTDSHeaderDto> headers);
        Task<List<EmployeeTDSHeaderDto>> GetTDSByEmployeeAsync(Guid employeeId);
        Task<List<EmployeeTDSHeaderDto>> GetTDSByFinancialYearAsync(Guid financialYearId);
        Task<List<EmployeeCtcWithTDSResponseDto>> GetEmployeeCtcByEmployeeIdAsync(Guid employeeId);
        Task<List<object>> GetDistinctFinancialYearsAsync();

        //.........................................x..............................................x.........................................x....................................x......................x
        Task<ProfessionalTaxResponse> CreateProfessionalTax(ProfessionalTaxDto UserForProfessionalTax);

        List<ProfessionalTaxDto> ProfessionalTaxList();

        Task<ProfessionalTaxDto> ProfessionalTaxById(Guid guidprofessionalTaxId);

        Task<ProfessionalTaxResponse> ProfessionalTaxUpdate(ProfessionalTaxDto UserForProfessionalTax);

        Task<bool> DeleteProfessionalTax(Guid guidprofessionalTaxId);




        Task<ProfessionalTaxSlabResponse> CreateProfessionalTaxSlab(ProfessionalTaxSlabDto UserForProfessionalTaxSlabDto);

        List<ProfessionalTaxSlabDto> ProfessionalTaxSlabList();

        Task<ProfessionalTaxSlabDto> ProfessionalTaxSlabById(Guid guidprofessionalTaxSlabId);

        Task<ProfessionalTaxSlabResponse> ProfessionalTaxSlabUpdate(ProfessionalTaxSlabDto UserForProfessionalTaxSlabDto);

        Task<bool> DeleteProfessionalTaxSlab(Guid guidprofessionalTaxSlabId);


    }
}
