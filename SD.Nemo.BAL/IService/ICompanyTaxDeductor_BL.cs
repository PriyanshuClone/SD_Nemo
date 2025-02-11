using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ICompanyTaxDeductor_BL
    {

        Task<CompanyTaxDeductorResponseDto> CreatCompanyTaxDeductor(CompanyTaxDeductorDto UserForTaxDeductor);

        List<CompanyTaxDeductorDto> CompanyTaxDeductorList(Guid BranchId);

        Task<CompanyTaxDeductorDto> CompanyTaxDeductorById(Guid guidCompanyTaxDeductorId);

        Task<CompanyTaxDeductorResponseDto> CompanyTaxDeductorUpdate(CompanyTaxDeductorDto UserForTaxDeductor);

        Task<bool> DeleteTaxDeductorCompany(Guid guidCompanyTaxDeductorId);


    }
}
