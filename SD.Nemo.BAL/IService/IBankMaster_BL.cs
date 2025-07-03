using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IBankMaster_BL
    {
        Task<EmployeeBankDetailResponseDto> CreateBankMaster(BankMasterDto bankMasterDto);

        List<BankMasterFieldResponseDto> BankMasterList();

        Task<BankMasterFieldResponseDto> BankMasterById(Guid BankMasterId);

        Task<EmployeeBankDetailResponseDto> UpdateBankMaster(BankMasterDto bankMasterDto);

        Task<bool> DeleteBankMaster(Guid BankMasterId);
        //Annual Component...............x....................x..............................x............................x.............................x................x


        Task<EmployeeBankDetailResponseDto> CreateAnnualComponent(List<AnnualComponentsDto> annualComponentsDto);
        List<AnnualComponentsResponseDto> AnnualComponentList();
        Task<bool> DeleteAnnualComponent(Guid AnnualComponentsId);
       // Task<List<EmployeeCtc>> GetEmployeesForAnnualComponent(List<Guid> payHeadIds);

        Task<List<EmployeeForAnnualComponentResponseDto>> GetEmployeesForAnnualComponent(List<Guid> payHeadIds);


        Task<List<PayHead>> GetAnnualPayHeadsAsync();

        Task<List<AnnualComponentSalaryResponseDto>> GetAnnualComponentsAsync(string monthName, Guid financialYearId);

    }
}
