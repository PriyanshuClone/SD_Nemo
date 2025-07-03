using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IBankMaster_DL
    {
        Task<BankMaster> CreateBankMaster(BankMaster bankMaster);
        List<BankMaster> BankMasterList();
        Task<BankMaster> BankMasterById(Guid BankMasterId);

        Task<BankMaster> UpdateBankMaster(BankMaster bankMaster);

        Task<bool> DeleteBankMaster(Guid BankMasterId);
        //Annual Component...............x....................x..............................x............................x.............................x................x


        Task<AnnualComponents> CreateAnnualComponet(AnnualComponents annual);

        List<AnnualComponents> AnnualComponetList();
        Task<bool> DeleteAnnualComponet(Guid AnnualComponentsId);

        // Task<List<EmployeeCtc>> GetEmployeesForAnnualComponnt();
        //Task<List<EmployeeCtc>> GetEmployeesForAnnualComponnt(List<Guid> payHeadIds);
        Task<List<EmployeeForAnnualComponentResponseDto>> GetEmployeesForAnnualComponentAsync(List<Guid> payHeadIds);

        Task<List<PayHead>> GetAnnualPayHeadsAsync();
        Task<List<AnnualComponentSalaryResponseDto>> GetAnnualComponentsAsync(string monthName, Guid financialYearId);



    }
}
