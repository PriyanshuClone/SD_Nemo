using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ICompanyBranchService_BL
    {
        /// <summary>
        ///  this is interface
        /// </summary>
        /// <param name="UserForCompanyBranch"></param>
        /// <returns></returns>
        Task<CompanyBranchResponseDto> CreateCompanyBranch(CompanyBrachRequestDto UserForCompanyBranch);

        List<CompanyBrachRequestDto> CompanyBranchList();


        Task<CompanyBrachRequestDto> CompanyBranchById(Guid GuidCompanyBranchId);

        Task<CompanyBranchResponseDto> CompanyBranchUpdate(CompanyBrachRequestDto UserForCompanyBranch);

        Task<bool> DeleteCompanyBranch(Guid GuidCompanyBranchId);
        List<CompanyBrachFildResponseDto> CompanyBranchListByCompanyGuid(Guid CompanyId);






        // Company Branch Detail



        Task<CompanyBranchContactDetailResponseDto> CreateCompanyBranchContactDetail(CompanyBranchContactRequestDetailDto UserCompanyBranchContactRequestDetailDto);

        List<CompanyBranchContactRequestDetailDto> CompanyBranchContactDetailList();

        Task<CompanyBranchContactRequestDetailDto> CompanyBranchContactDetailById(Guid GuidCompanyBranchContactDetailsId);

        Task<CompanyBranchContactDetailResponseDto> CompanyBranchContactDetailUpdate(CompanyBranchContactRequestDetailDto UserCompanyBranchContactRequestDetailDto);

        Task<bool> DeleteCompanyBranchContactDetail(Guid GuidCompanyBranchContactDetailsId);
        List<CompanyBranchContactRequestDetailDto> CompanyContactListByCompanyBranch(Guid CompanyBranchId);

        //BranchAddress..........................x.............................x...............................x...................................x

        Task<CompanyBranchResponseDto> CreateCompanyBranchAddress(BranchAddressDetailDto UserForCompanyBranch);

        List<BranchAddressDetailDto> CompanyBranchAddressList();


        Task<BranchAddressDetailDto> CompanyBranchAddressById(Guid GuidBranchAddressId);

        Task<CompanyBranchResponseDto> CompanyBranchAddressUpdate(BranchAddressDetailDto UserForCompanyBranch);

        Task<bool> DeleteCompanyBranchAddress(Guid GuidBranchAddressId);
        List<BranchAddressDetailFieldDto> CompanyBranchAddressListByBranchid(Guid BranchId);

    }
}
