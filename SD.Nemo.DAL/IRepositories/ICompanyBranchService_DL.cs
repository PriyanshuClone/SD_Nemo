using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ICompanyBranchService_DL
    {
        Task<CompanyBranch> CreateCompanyBranch(CompanyBranch tblCompanyBranch);

        List<CompanyBranch> CompanyBranchList();

        Task<CompanyBranch> CompanyBranchById(Guid GuidCompanyBranchId);

        Task<CompanyBranch> CompanyBranchUpdate(CompanyBranch tblCompanyBranch);

        Task<bool> DeleteCompanyBranch(Guid GuidCompanyBranchId);
        List<CompanyBranch> CompanyBranchListByCompanyGuid(Guid CompanyId);


        // company branch detail



        Task<CompanyBranchContactDetail> CreateCompanyBranchContactDetail(CompanyBranchContactDetail tblCompanyBranchContactDetail);

        List<CompanyBranchContactDetail> CompanyBranchContactDetailList();

        Task<CompanyBranchContactDetail> CompanyBranchContactDetailById(Guid GuidCompanyBranchContactDetailsId);

        Task<CompanyBranchContactDetail> CompanyBranchContactDetailUpdate(CompanyBranchContactDetail tblCompanyBranchContactDetail);

        Task<bool> DeleteCompanyBranchContactDetail(Guid GuidCompanyBranchContactDetailsId);

        List<CompanyBranchContactDetail> CompanyContactListByCompanyBranch(Guid CompanyBranchId);


        //BranchAddress..........................x.............................x...............................x...................................x

        Task<BranchAddressDetail> CreateCompanyBranchAddress(BranchAddressDetail branchAddressDetail);

        List<BranchAddressDetail> CompanyBranchAddressList();

        Task<BranchAddressDetail> CompanyBranchAddressById(Guid GuidBranchAddressId);

        Task<BranchAddressDetail> CompanyBranchAddressUpdate(BranchAddressDetail branchAddressDetail);

        Task<bool> DeleteCompanyBranchAddress(Guid GuidBranchAddressId);
        List<BranchAddressDetail> CompanyBranchAddressListByBranchid(Guid BranchId);



    }
}
