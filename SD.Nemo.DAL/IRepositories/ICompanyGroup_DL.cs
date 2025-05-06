using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ICompanyGroup_DL
    {

        Task<CompanyGroup> CreateCompanyGroup(CompanyGroup company);
        Task<CompanyGroup> CreateCompanyGroupRegistration(CompanyGroup companyGroup, string schema);
        List<CompanyGroup> CompanyGroupList();
        Task<CompanyGroup> CompanyGroupById(Guid guidCompanyGroupId);

        Task<CompanyGroup> CompanyGroupUpdate(CompanyGroup company);

        Task<bool> DeleteCompanyGroup(Guid guidCompanyGroupId);


    }
}
