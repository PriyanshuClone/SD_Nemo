using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ICompanyStatutoryIdentity_DL
    {
        Task<CompanyStatutoryIdentity> CreateCompanyStatutoryIdentity(CompanyStatutoryIdentity companyStatutoryIdentity);
        List<CompanyStatutoryIdentity> CompanyStatutoryList();
        Task<CompanyStatutoryIdentity> CompanyStatutoryById(Guid Id);

        Task<CompanyStatutoryIdentity> CompanyStatutoryUpdate(CompanyStatutoryIdentity companyStatutoryIdentity);

        Task<bool> DeleteCompanyStatutory(Guid Id);

        List<CompanyStatutoryIdentity> CompanyStatutoryListByCompanyBranchId(Guid CompanyBranchId);

    }
}
