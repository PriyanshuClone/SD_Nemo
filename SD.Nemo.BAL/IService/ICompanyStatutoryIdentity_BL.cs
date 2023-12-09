using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ICompanyStatutoryIdentity_BL
    {
        Task<CompanyStatutoryIdentityResponseDto> CreateCompanyStatutoryIdentity(CompanyStatutoryIdentityDto UserForCompanyStatutory);

        List<CompanyStatutoryIdentityDto> CompanyStatutoryList();

        Task<CompanyStatutoryIdentityDto> CompanyStatutoryById(Guid Id);

        Task<CompanyStatutoryIdentityResponseDto> CompanyStatutoryUpdate(CompanyStatutoryIdentityDto UserForComoanyStatutory);

        Task<bool> DeleteCompanyStatutory(Guid Id);

        List<CompanyStatutoryIdentityDto> CompanyStatutoryListByCompanyBranchId(Guid CompanyBranchId);

    }
}
