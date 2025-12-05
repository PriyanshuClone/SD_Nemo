using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ICompanyService_BL
    {
        Task<CompanyResponseDto> CreatCompanyRegitration(CompanyWithGroupRegitrationDto UserForCompany);

        Task<CompanyResponseDto> CreateCompany(CompanyRequestDto UserForCompany);

        List<CompanyResponseFiledDto> CompanyList();

        Task<CompanyResponseFiledDto> CompanyById(Guid guidCompanyId);

        Task<CompanyResponseDto> CompanyUpdate(CompanyRequestDto UserForCompany);

        Task<bool> DeleteCompany(Guid guidCompanyId);

        Task<bool> CheckCompanyNameExists(string companyName);




    }
}
