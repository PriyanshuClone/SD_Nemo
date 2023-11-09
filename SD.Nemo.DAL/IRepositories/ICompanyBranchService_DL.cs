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
        Task<TblCompanyBranch> CreateCompanyBranch(TblCompanyBranch tblCompanyBranch);

        List<TblCompanyBranch> CompanyBranchList();

        Task<TblCompanyBranch> CompanyBranchById(Guid GuidCompanyBranchId);

        Task<TblCompanyBranch> CompanyBranchUpdate(TblCompanyBranch tblCompanyBranch);

        Task<bool> DeleteCompanyBranch(Guid GuidCompanyBranchId);


        // company branch detail



        Task<TblCompanyBranchContactDetail> CreateCompanyBranchContactDetail(TblCompanyBranchContactDetail tblCompanyBranchContactDetail);

        List<TblCompanyBranchContactDetail> CompanyBranchContactDetailList();

        Task<TblCompanyBranchContactDetail> CompanyBranchContactDetailById(Guid GuidCompanyBranchContactDetailsId);

        Task<TblCompanyBranchContactDetail> CompanyBranchContactDetailUpdate(TblCompanyBranchContactDetail tblCompanyBranchContactDetail);

        Task<bool> DeleteCompanyBranchContactDetail(Guid GuidCompanyBranchContactDetailsId);



    }
}
