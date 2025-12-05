using Microsoft.AspNetCore.Identity;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ICompanyService_DL
    {
        Task<Company>CreateCompany(Company company);
        Task<Company> CreateCompanyRegistration(Company company, string schema);
        List<Company> CompanyList();
        Task<Company> CompanyById(Guid guidCompanyId);

        Task<Company> CompanyUpdate(Company company);

        Task<bool> DeleteCompany(Guid guidCompanyId);

        Task<bool> CheckCompanyNameExists(string companyName);

    }
}
