using SD.Nemo.BAL.DtoModels;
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

        List<BankMasterDto> BankMasterList();

        Task<BankMasterDto> BankMasterById(Guid BankMasterId);

        Task<EmployeeBankDetailResponseDto> UpdateBankMaster(BankMasterDto bankMasterDto);

        Task<bool> DeleteBankMaster(Guid BankMasterId);
    }
}
