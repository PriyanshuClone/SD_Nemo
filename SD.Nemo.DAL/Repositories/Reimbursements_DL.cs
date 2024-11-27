using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;

//using SD.Nemo.DAL.Migrations;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class Reimbursements_DL : IReimbursements_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Reimbursements_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<SD_Nemo_API.Data.ReimbursementsHead> CreateReimbursementsHead(SD_Nemo_API.Data.ReimbursementsHead reimbursementsHead)
        {
            var result = await _SD_NemoDbContext.AddAsync(reimbursementsHead);
            await _SD_NemoDbContext.SaveChangesAsync();
            return reimbursementsHead;
        }

        public List<SD_Nemo_API.Data.ReimbursementsHead> ReimbursementsHeadList()
        {
            var result = _SD_NemoDbContext;
            return result.ReimbursementsHeads.ToList();
        }

        public async Task<SD_Nemo_API.Data.ReimbursementsHead> ReimbursementsHeadById(Guid GuidReimbursementsHeadId)
        {
            var result = await _SD_NemoDbContext.ReimbursementsHeads.FindAsync(GuidReimbursementsHeadId);
            return result;
        }

        public async Task<SD_Nemo_API.Data.ReimbursementsHead> ReimbursementsHeadUpdate(SD_Nemo_API.Data.ReimbursementsHead reimbursementsHead)
        {
            _SD_NemoDbContext.Entry(reimbursementsHead).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return reimbursementsHead;
        }

        public async Task<bool> DeleteReimbursementsHead(Guid GuidReimbursementsHeadId)
        {
            var ReimbursementsHead = await _SD_NemoDbContext.ReimbursementsHeads.FirstOrDefaultAsync(x => x.Id == GuidReimbursementsHeadId);
            var result = _SD_NemoDbContext.ReimbursementsHeads.Remove(ReimbursementsHead);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<EmployeeReimbursement> CreateEmployeeReimbursement(EmployeeReimbursement employeeReimbursements)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeReimbursements);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeReimbursements;
        }

        public List<EmployeeReimbursement> EmployeeReimbursementList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeReimbursements.ToList();
        }

        public async Task<EmployeeReimbursement> EmployeeReimbursementById(Guid GuidEmployeeReimbursementsId)
        {
            var result = await _SD_NemoDbContext.EmployeeReimbursements.FindAsync(GuidEmployeeReimbursementsId);
            return result;
        }

        public async Task<EmployeeReimbursement> EmployeeReimbursementUpdate(EmployeeReimbursement employeeReimbursements)
        {
            _SD_NemoDbContext.Entry(employeeReimbursements).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeReimbursements;
        }

        public async Task<bool> DeleteEmployeeReimbursement(Guid GuidEmployeeReimbursementsId)
        {
            var employeeReimbursements = await _SD_NemoDbContext.EmployeeReimbursements.FirstOrDefaultAsync(x => x.Id == GuidEmployeeReimbursementsId);
            var result = _SD_NemoDbContext.EmployeeReimbursements.Remove(employeeReimbursements);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //Reimburshment Master APis Created by priyanshu on 23/11/24 ....................................................x...................................................x............................x

        public async Task<ReimburshmentMaster> CreateReimbursementMaster(ReimburshmentMaster reimburshmentMaster)
        {
            var result = await _SD_NemoDbContext.AddAsync(reimburshmentMaster);
            await _SD_NemoDbContext.SaveChangesAsync();
            return reimburshmentMaster;
        }

        public List<ReimburshmentMaster> ReimbursementMasterList()
        {
            var result = _SD_NemoDbContext;
            return result.ReimburshmentMasters.ToList();
        }

        public async Task<ReimburshmentMaster> ReimbursementMasterById(Guid GuidReimbursementsId)
        {
            var result = await _SD_NemoDbContext.ReimburshmentMasters.FindAsync(GuidReimbursementsId);
            return result;
        }

        public async Task<ReimburshmentMaster> ReimbursementMasterUpdate(ReimburshmentMaster reimburshmentMaster)
        {
            _SD_NemoDbContext.Entry(reimburshmentMaster).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return reimburshmentMaster;
        }

        public async Task<bool> DeleteReimbursementMaster(Guid GuidReimbursementsId)
        {
            var ReimbursementsMaster = await _SD_NemoDbContext.ReimburshmentMasters.FirstOrDefaultAsync(x => x.ReimburshmentMasterId == GuidReimbursementsId);
            var result = _SD_NemoDbContext.ReimburshmentMasters.Remove(ReimbursementsMaster);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        //Reimburshment Limit APis Created by priyanshu on 23/11/24 ....................................................x...................................................x............................x

        public async Task<ReimburshmentLimits> CreateReimbursementLimit(ReimburshmentLimits reimburshmentLimits)
        {
            var result = await _SD_NemoDbContext.AddAsync(reimburshmentLimits);
            await _SD_NemoDbContext.SaveChangesAsync();
            return reimburshmentLimits;
        }

        public List<ReimburshmentLimits> ReimbursementLimitList()
        {
            var result = _SD_NemoDbContext;
            return result.ReimburshmentLimits.ToList();
        }

        public async Task<ReimburshmentLimits> ReimbursementLimitById(Guid GuidReimbursementsLimitId)
        {
            var result = await _SD_NemoDbContext.ReimburshmentLimits.FindAsync(GuidReimbursementsLimitId);
            return result;
        }

        public async Task<ReimburshmentLimits> ReimbursementLimitUpdate(ReimburshmentLimits reimburshmentLimits)
        {
            _SD_NemoDbContext.Entry(reimburshmentLimits).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return reimburshmentLimits;
        }

        public async Task<bool> DeleteReimbursementLimit(Guid GuidReimbursementsLimitId)
        {
            var ReimbursementsMaster = await _SD_NemoDbContext.ReimburshmentLimits.FirstOrDefaultAsync(x => x.ReimburshmentLimitsId == GuidReimbursementsLimitId);
            var result = _SD_NemoDbContext.ReimburshmentLimits.Remove(ReimbursementsMaster);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
