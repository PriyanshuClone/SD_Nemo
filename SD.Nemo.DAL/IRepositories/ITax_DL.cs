using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SD.Nemo.DAL.Repositories.Tax_DL;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ITax_DL
    {
        //........................................x.............................................x......................................x........................................x........................x
        Task<TDSStandardDeduction> CreateTDSStandardDeduction(TDSStandardDeduction professionalTax);
        List<TDSStandardDeduction> TDSStandardDeductionList();
        Task<TDSStandardDeduction> TDSStandardDeductionListById(Guid TDSStandardDeductionID);

        Task<TDSStandardDeduction> TDSStandardDeductionUpdate(TDSStandardDeduction professionalTax);

        Task<List<TDSStandardDeduction>> GetActiveStandardDeductionsWithSlabsAsync();
        //........................................x.............................................x......................................x........................................x........................x
        Task<TDSSlabsSetting> CreateTDSSlabsSetting(TDSSlabsSetting professionalTax);
        List<TDSSlabsSetting> TDSSlabsSettingList();
        Task<TDSSlabsSetting> TDSSlabsSettingListById(Guid TDSSlabsSettingID);

        Task<TDSSlabsSetting> TDSSlabsSettingUpdate(TDSSlabsSetting professionalTax);
        Task<List<EmployeeDetailTDSResponseDto>> GetEmployeeSalarySummaryAsync(Guid financialYearId);
        Task<(Guid Id, decimal? Amount)> GetLatestStandardDeductionAsync();
        Task<List<TDSSlab>> GetTDSSlabsAsync(Guid standardDeductionId);
        Task<EmployeeTDSHeader?> GetEmployeeTDSHeaderAsync(Guid employeeId, Guid FinancialYearID);
        Task<List<EmployeeTDSSchedule>> GetEmployeeTDSSchedulesAsync(Guid headerId);

        Task AddHeaderAsync(EmployeeTDSHeader header);
        Task AddScheduleAsync(EmployeeTDSSchedule schedule);
        Task SaveChangesAsync();
        Task<List<EmployeeTDSSchedule>> GetPendingSchedulesAsync(Guid headerId);
        void RemoveSchedules(List<EmployeeTDSSchedule> schedules);

        Task<EmployeeCtc?> GetActiveEmployeeCtcAsync(Guid employeeId);
        Task<EmployeeCtcDetail?> GetTdsCtcDetailAsync(Guid employeeCtcId);
        void UpdateEmployeeCtcDetail(EmployeeCtcDetail detail);
        Task<List<EmployeeTDSHeader>> GetHeadersByEmployeeAsync(Guid employeeId);
        Task<List<EmployeeTDSHeader>> GetHeadersByFinancialYearAsync(Guid financialYearId);
        Task<List<EmployeeCtc>> GetEmployeeCtcByEmployeeIdAsync(Guid employeeId);
        Task<List<object>> GetDistinctFinancialYearsFromTDSAsync();

        //........................................x.............................................x......................................x........................................x........................x

        Task<ProfessionalTax> CreateProfessionalTax(ProfessionalTax professionalTax);
        List<ProfessionalTax> ProfessionalTaxList();
        Task<ProfessionalTax> ProfessionalTaxById(Guid guidprofessionalTaxId);

        Task<ProfessionalTax> ProfessionalTaxUpdate(ProfessionalTax professionalTax);

        Task<bool> DeleteProfessionalTax(Guid guidprofessionalTaxId);


        //////


        Task<ProfessionalTaxSlab> CreateProfessionalTaxSlab(ProfessionalTaxSlab professionalTaxSlab);
        List<ProfessionalTaxSlab> ProfessionalTaxSlabList();
        Task<ProfessionalTaxSlab> ProfessionalTaxSlabById(Guid guidprofessionalTaxSlabId);

        Task<ProfessionalTaxSlab> ProfessionalTaxSlabUpdate(ProfessionalTaxSlab professionalTaxSlab);

        Task<bool> DeleteProfessionalTaxSlab(Guid guidprofessionalTaxSlabId);



    }
}
