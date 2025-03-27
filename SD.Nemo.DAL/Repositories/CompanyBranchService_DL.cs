using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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

        private readonly ITenantDbContextFactory _dbContextFactory;
        private readonly ILogger<CompanyBranchService_DL> _logger;
        public CompanyBranchService_DL (ITenantDbContextFactory dbContextFactory, ILogger<CompanyBranchService_DL> logger)
        {
            _dbContextFactory = dbContextFactory;
            _logger = logger;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<CompanyBranch> CreateCompanyBranch(CompanyBranch tblCompanyBranch)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CreateCompanyBranch in DAL start here..");
            var result = await _SD_NemoDbContext.AddAsync(tblCompanyBranch);
            _SD_NemoDbContext.SaveChanges();
            _logger.LogInformation("CreateCompanyBranch in DAL end here..");
            return tblCompanyBranch;
        }

        public List<CompanyBranch> CompanyBranchList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyBranchList in  DAl start here..");
            var result = _SD_NemoDbContext;
            _logger.LogInformation("CompanyBranchList in  DAl end here..");

            return result.CompanyBranches.ToList();
        }


        public async Task<CompanyBranch> CompanyBranchById(Guid GuidCompanyBranchId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyBranchById in DAl start here..");
            var companyBranchdto = await _SD_NemoDbContext.CompanyBranches.FindAsync(GuidCompanyBranchId);
            _logger.LogInformation("CompanyBranchById in DAl end here..");
            return companyBranchdto;
        }


        public List<CompanyBranch> CompanyBranchListByCompanyGuid(Guid CompanyId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyBranchListByCompanyGuid in  DAl start here..");
            var companyBranch = _SD_NemoDbContext.CompanyBranches.Include(C => C.Currency).Where(x => x.CompanyId == CompanyId).ToList();
            //var result = _SD_NemoDbContext.CompanyBranches.ToList(companyBranchdto);
            _logger.LogInformation("CompanyBranchListByCompanyGuid in  DAl end here..");

            return companyBranch;
        }



        public async Task<CompanyBranch> CompanyBranchUpdate(CompanyBranch tblCompanyBranch)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyBranchUpdate in DAl start here..");
            _SD_NemoDbContext.Entry(tblCompanyBranch).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            //_SD_NemoDbContext.SaveChanges();
            _logger.LogInformation("CompanyBranchUpdate in DAl end here..");
            return tblCompanyBranch;
        }


        public async Task<bool> DeleteCompanyBranch(Guid GuidCompanyBranchId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("DeleteCompanyBranch in DAl start here..");
            var CompanyBranchToDelet = await _SD_NemoDbContext.CompanyBranches.FirstOrDefaultAsync(x => x.Id == GuidCompanyBranchId);
            var result = _SD_NemoDbContext.CompanyBranches.Remove(CompanyBranchToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            _logger.LogInformation("DeleteCompanyBranch in DAl end here..");
            return true;
        }




        //  company branch detail





        public async Task<CompanyBranchContactDetail> CreateCompanyBranchContactDetail(CompanyBranchContactDetail tblCompanyBranchContactDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CreateCompanyBranchContactDetail in Dl start here..");
            var result = await _SD_NemoDbContext.AddAsync(tblCompanyBranchContactDetail);
            _SD_NemoDbContext.SaveChanges();
            _logger.LogInformation("CreateCompanyBranchContactDetail in Dl end here..");
            return tblCompanyBranchContactDetail;
        }


        public List<CompanyBranchContactDetail> CompanyBranchContactDetailList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyBranchContactDetailList in Dl start here..");

            var result = _SD_NemoDbContext;
            _logger.LogInformation("CompanyBranchContactDetailList in Dl end here..");

            return result.CompanyBranchContactDetails.ToList();

        }


        public List<CompanyBranchContactDetail> CompanyContactListByCompanyBranch(Guid CompanyBranchId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyContactListByCompanyBranch in Dl start here..");

            var companyBranch = _SD_NemoDbContext.CompanyBranchContactDetails.Where(x => x.CompanyBranchId == CompanyBranchId).ToList();
            //var result = _SD_NemoDbContext.CompanyBranches.ToList(companyBranchdto);

            _logger.LogInformation("CompanyContactListByCompanyBranch in Dl end here..");

            return companyBranch;
        }



        public async Task<CompanyBranchContactDetail> CompanyBranchContactDetailById(Guid GuidCompanyBranchContactDetailsId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyBranchContactDetailById in Dl start here..");

            var companyBranchDetaildto = await _SD_NemoDbContext.CompanyBranchContactDetails.FindAsync(GuidCompanyBranchContactDetailsId);

            _logger.LogInformation("CompanyBranchContactDetailById in Dl end here..");

            return companyBranchDetaildto;

        }


        public async Task<CompanyBranchContactDetail> CompanyBranchContactDetailUpdate(CompanyBranchContactDetail tblCompanyBranchContactDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyBranchContactDetailUpdate in Dl start here..");

            _SD_NemoDbContext.Entry(tblCompanyBranchContactDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            //_SD_NemoDbContext.SaveChanges();
            _logger.LogInformation("CompanyBranchContactDetailUpdate in Dl end here..");

            return tblCompanyBranchContactDetail;
        }


        public async Task<bool> DeleteCompanyBranchContactDetail(Guid GuidCompanyBranchContactDetailsId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("DeleteCompanyBranchContactDetail in Dl start here..");
            var CompanyBranchDetailToDelet = await _SD_NemoDbContext.CompanyBranchContactDetails.FirstOrDefaultAsync(x => x.Id == GuidCompanyBranchContactDetailsId);
            var result = _SD_NemoDbContext.CompanyBranchContactDetails.Remove(CompanyBranchDetailToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            _logger.LogInformation("DeleteCompanyBranchContactDetail in Dl end here..");

            return true;
        }


        //BranchAddress..........................x.............................x...............................x...................................x

        public async Task<BranchAddressDetail> CreateCompanyBranchAddress(BranchAddressDetail branchAddressDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CreateCompanyBranchAddress in Dl start here..");

            var result = await _SD_NemoDbContext.AddAsync(branchAddressDetail);
            _SD_NemoDbContext.SaveChanges();

            _logger.LogInformation("CreateCompanyBranchAddress in Dl end here..");
            return branchAddressDetail;
        }

        public List<BranchAddressDetail> CompanyBranchAddressList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyBranchAddressList in Dl start here..");
            var result = _SD_NemoDbContext;
            return result.BranchAddressDetails.Include(C => C.Country).Include(S => S.State).Include(t => t.City)
                .ToList();
        }


        public async Task<BranchAddressDetail> CompanyBranchAddressById(Guid GuidBranchAddressId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyBranchAddressById in Dl start here..");

            var companyBranchaddressdto = await _SD_NemoDbContext.BranchAddressDetails.FindAsync(GuidBranchAddressId);

            _logger.LogInformation("CompanyBranchAddressById in Dl end here..");

            return companyBranchaddressdto;
        }


        public List<BranchAddressDetail> CompanyBranchAddressListByBranchid(Guid BranchId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyBranchAddressListByBranchid in Dl start here..");

            var companyBranchaddress = _SD_NemoDbContext.BranchAddressDetails.Include(C=>C.Country).Include(S=>S.State).Include(t=>t.City)
                .Where(x => x.CompanyBranchId == BranchId).ToList();

            _logger.LogInformation("CompanyBranchAddressListByBranchid in Dl end here..");

            return companyBranchaddress;
        }



        public async Task<BranchAddressDetail> CompanyBranchAddressUpdate(BranchAddressDetail branchAddressDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyBranchAddressUpdate in Dl start here..");

            _SD_NemoDbContext.Entry(branchAddressDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            //_SD_NemoDbContext.SaveChanges();
            _logger.LogInformation("CompanyBranchAddressUpdate in Dl end here..");

            return branchAddressDetail;
        }


        public async Task<bool> DeleteCompanyBranchAddress(Guid GuidBranchAddressId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("DeleteCompanyBranchAddress in Dl start here..");

            var CompanyBranchaadressToDelet = await _SD_NemoDbContext.BranchAddressDetails.FirstOrDefaultAsync(x => x.Id == GuidBranchAddressId);
            var result = _SD_NemoDbContext.BranchAddressDetails.Remove(CompanyBranchaadressToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("DeleteCompanyBranchAddress in Dl end here..");

            return true;
        }






    }
}
