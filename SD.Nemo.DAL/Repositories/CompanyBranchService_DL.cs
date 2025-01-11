using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class CompanyBranchService_DL : ICompanyBranchService_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public CompanyBranchService_DL (SD_NemoDbContext  SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }




        public async Task<CompanyBranch> CreateCompanyBranch(CompanyBranch tblCompanyBranch)
        {
            var result = await _SD_NemoDbContext.AddAsync(tblCompanyBranch);
            _SD_NemoDbContext.SaveChanges();
            return tblCompanyBranch;
        }

        public List<CompanyBranch> CompanyBranchList()
        {
            var result = _SD_NemoDbContext;
            return result.CompanyBranches.ToList();
        }


        public async Task<CompanyBranch> CompanyBranchById(Guid GuidCompanyBranchId)
        {
            var companyBranchdto = await _SD_NemoDbContext.CompanyBranches.FindAsync(GuidCompanyBranchId);

            return companyBranchdto;
        }


        public List<CompanyBranch> CompanyBranchListByCompanyGuid(Guid CompanyId)
        {
            var companyBranch = _SD_NemoDbContext.CompanyBranches.Include(C => C.Currency).Where(x => x.CompanyId == CompanyId).ToList();
            //var result = _SD_NemoDbContext.CompanyBranches.ToList(companyBranchdto);
            return companyBranch;
        }



        public async Task<CompanyBranch> CompanyBranchUpdate(CompanyBranch tblCompanyBranch)
        {
            _SD_NemoDbContext.Entry(tblCompanyBranch).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            //_SD_NemoDbContext.SaveChanges();
            return tblCompanyBranch;
        }


        public async Task<bool> DeleteCompanyBranch(Guid GuidCompanyBranchId)
        {
            var CompanyBranchToDelet = await _SD_NemoDbContext.CompanyBranches.FirstOrDefaultAsync(x => x.Id == GuidCompanyBranchId);
            var result = _SD_NemoDbContext.CompanyBranches.Remove(CompanyBranchToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




        //  company branch detail





        public async Task<CompanyBranchContactDetail> CreateCompanyBranchContactDetail(CompanyBranchContactDetail tblCompanyBranchContactDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(tblCompanyBranchContactDetail);
            _SD_NemoDbContext.SaveChanges();
            return tblCompanyBranchContactDetail;
        }


        public List<CompanyBranchContactDetail> CompanyBranchContactDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.CompanyBranchContactDetails.ToList();
        }


        public List<CompanyBranchContactDetail> CompanyContactListByCompanyBranch(Guid CompanyBranchId)
        {
            var companyBranch = _SD_NemoDbContext.CompanyBranchContactDetails.Where(x => x.CompanyBranchId == CompanyBranchId).ToList();
            //var result = _SD_NemoDbContext.CompanyBranches.ToList(companyBranchdto);
            return companyBranch;
        }



        public async Task<CompanyBranchContactDetail> CompanyBranchContactDetailById(Guid GuidCompanyBranchContactDetailsId)
        {

            var companyBranchDetaildto = await _SD_NemoDbContext.CompanyBranchContactDetails.FindAsync(GuidCompanyBranchContactDetailsId);

            return companyBranchDetaildto;

        }


        public async Task<CompanyBranchContactDetail> CompanyBranchContactDetailUpdate(CompanyBranchContactDetail tblCompanyBranchContactDetail)
        {
            _SD_NemoDbContext.Entry(tblCompanyBranchContactDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            //_SD_NemoDbContext.SaveChanges();
            return tblCompanyBranchContactDetail;
        }


        public async Task<bool> DeleteCompanyBranchContactDetail(Guid GuidCompanyBranchContactDetailsId)
        {
            var CompanyBranchDetailToDelet = await _SD_NemoDbContext.CompanyBranchContactDetails.FirstOrDefaultAsync(x => x.Id == GuidCompanyBranchContactDetailsId);
            var result = _SD_NemoDbContext.CompanyBranchContactDetails.Remove(CompanyBranchDetailToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //BranchAddress..........................x.............................x...............................x...................................x

        public async Task<BranchAddressDetail> CreateCompanyBranchAddress(BranchAddressDetail branchAddressDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(branchAddressDetail);
            _SD_NemoDbContext.SaveChanges();
            return branchAddressDetail;
        }

        public List<BranchAddressDetail> CompanyBranchAddressList()
        {
            var result = _SD_NemoDbContext;
            return result.BranchAddressDetails.Include(C => C.Country).Include(S => S.State).Include(t => t.City)
                .ToList();
        }


        public async Task<BranchAddressDetail> CompanyBranchAddressById(Guid GuidBranchAddressId)
        {
            var companyBranchaddressdto = await _SD_NemoDbContext.BranchAddressDetails.FindAsync(GuidBranchAddressId);

            return companyBranchaddressdto;
        }


        public List<BranchAddressDetail> CompanyBranchAddressListByBranchid(Guid BranchId)
        {
            var companyBranchaddress = _SD_NemoDbContext.BranchAddressDetails.Include(C=>C.Country).Include(S=>S.State).Include(t=>t.City)
                .Where(x => x.CompanyBranchId == BranchId).ToList();
            return companyBranchaddress;
        }



        public async Task<BranchAddressDetail> CompanyBranchAddressUpdate(BranchAddressDetail branchAddressDetail)
        {
            _SD_NemoDbContext.Entry(branchAddressDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            //_SD_NemoDbContext.SaveChanges();
            return branchAddressDetail;
        }


        public async Task<bool> DeleteCompanyBranchAddress(Guid GuidBranchAddressId)
        {
            var CompanyBranchaadressToDelet = await _SD_NemoDbContext.BranchAddressDetails.FirstOrDefaultAsync(x => x.Id == GuidBranchAddressId);
            var result = _SD_NemoDbContext.BranchAddressDetails.Remove(CompanyBranchaadressToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }






    }
}
