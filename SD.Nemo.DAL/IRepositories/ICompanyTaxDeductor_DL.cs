using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ICompanyTaxDeductor_DL
    {
        Task<CompanyTaxDeductor> CreatCompanyTaxDeductor(CompanyTaxDeductor companyTaxDeductor);
        List<CompanyTaxDeductor> CompanyTaxDeductorList(Guid BranchID);
        Task<CompanyTaxDeductor> CompanyTaxDeductorById(Guid guidCompanyId);

        Task<CompanyTaxDeductor> CompanyTaxDeductorUpdate(CompanyTaxDeductor companyTaxDeductor);

        Task<bool> DeleteTaxDeductorCompany(Guid guidCompanyId);
    }
}
