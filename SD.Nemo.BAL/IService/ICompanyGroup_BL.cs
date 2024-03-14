using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ICompanyGroup_BL
    {

        Task<CompanyGroupResponse> CreateCompanyGroup(CompanyGroupDto UserForCompanyGroup);

        List<CompanyGroupDto> CompanyGroupList();

        Task<CompanyGroupDto> CompanyGroupById(Guid guidCompanyGroupId);

        Task<CompanyGroupResponse> CompanyGroupUpdate(CompanyGroupDto UserForCompanyGroup);

        Task<bool> DeleteCompanyGroup(Guid guidCompanyGroupId);


    }
}
