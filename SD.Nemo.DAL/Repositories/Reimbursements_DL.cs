using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;

//using SD.Nemo.DAL.Migrations;
using SD_Nemo_API.Data;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class Reimbursements_DL : IReimbursements_DL
    {
        private readonly ITenantDbContextFactory _dbContextFactory;
        public Reimbursements_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<SD_Nemo_API.Data.ReimbursementsHead> CreateReimbursementsHead(SD_Nemo_API.Data.ReimbursementsHead reimbursementsHead)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(reimbursementsHead);
            await _SD_NemoDbContext.SaveChangesAsync();
            return reimbursementsHead;
        }

        public List<SD_Nemo_API.Data.ReimbursementsHead> ReimbursementsHeadList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ReimbursementsHeads.ToList();
        }

        public async Task<SD_Nemo_API.Data.ReimbursementsHead> ReimbursementsHeadById(Guid GuidReimbursementsHeadId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.ReimbursementsHeads.FindAsync(GuidReimbursementsHeadId);
            return result;
        }

        public async Task<SD_Nemo_API.Data.ReimbursementsHead> ReimbursementsHeadUpdate(SD_Nemo_API.Data.ReimbursementsHead reimbursementsHead)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(reimbursementsHead).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return reimbursementsHead;
        }

        public async Task<bool> DeleteReimbursementsHead(Guid GuidReimbursementsHeadId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var ReimbursementsHead = await _SD_NemoDbContext.ReimbursementsHeads.FirstOrDefaultAsync(x => x.Id == GuidReimbursementsHeadId);
            var result = _SD_NemoDbContext.ReimbursementsHeads.Remove(ReimbursementsHead);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<EmployeeReimbursement> CreateEmployeeReimbursement(EmployeeReimbursement employeeReimbursements)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeReimbursements);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeReimbursements;
        }

        public List<EmployeeReimbursement> EmployeeReimbursementList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeReimbursements.ToList();
        }

        public async Task<EmployeeReimbursement> EmployeeReimbursementById(Guid GuidEmployeeReimbursementsId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.EmployeeReimbursements.FindAsync(GuidEmployeeReimbursementsId);
            return result;
        }

        public async Task<EmployeeReimbursement> EmployeeReimbursementUpdate(EmployeeReimbursement employeeReimbursements)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeeReimbursements).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeReimbursements;
        }

        public async Task<bool> DeleteEmployeeReimbursement(Guid GuidEmployeeReimbursementsId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeReimbursements = await _SD_NemoDbContext.EmployeeReimbursements.FirstOrDefaultAsync(x => x.Id == GuidEmployeeReimbursementsId);
            var result = _SD_NemoDbContext.EmployeeReimbursements.Remove(employeeReimbursements);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //Reimburshment Master APis Created by priyanshu on 23/11/24 ....................................................x...................................................x............................x

        public async Task<ReimburshmentMaster> CreateReimbursementMaster(ReimburshmentMaster reimburshmentMaster)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(reimburshmentMaster);
            await _SD_NemoDbContext.SaveChangesAsync();
            return reimburshmentMaster;
        }

        public List<ReimburshmentMaster> ReimbursementMasterList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ReimburshmentMasters.ToList();
        }

        public async Task<ReimburshmentMaster> ReimbursementMasterById(Guid GuidReimbursementsId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.ReimburshmentMasters.FindAsync(GuidReimbursementsId);
            return result;
        }

        public async Task<ReimburshmentMaster> ReimbursementMasterUpdate(ReimburshmentMaster reimburshmentMaster)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(reimburshmentMaster).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return reimburshmentMaster;
        }

        public async Task<bool> DeleteReimbursementMaster(Guid GuidReimbursementsId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var ReimbursementsMaster = await _SD_NemoDbContext.ReimburshmentMasters.FirstOrDefaultAsync(x => x.ReimburshmentMasterId == GuidReimbursementsId);
            var result = _SD_NemoDbContext.ReimburshmentMasters.Remove(ReimbursementsMaster);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        //Reimburshment Limit APis Created by priyanshu on 23/11/24 ....................................................x...................................................x............................x

        public async Task<ReimburshmentLimits> CreateReimbursementLimit(ReimburshmentLimits reimburshmentLimits)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(reimburshmentLimits);
            await _SD_NemoDbContext.SaveChangesAsync();
            return reimburshmentLimits;
        }

        public List<ReimburshmentLimits> ReimbursementLimitList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ReimburshmentLimits.Include(D => D.Designation).Include(R => R.ReimburshmentMaster)
                .ToList();
        }

        public async Task<ReimburshmentLimits> ReimbursementLimitById(Guid GuidReimbursementsLimitId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.ReimburshmentLimits.Include(D => D.Designation).Include(R => R.ReimburshmentMaster)
                .FirstOrDefaultAsync(x => x.ReimburshmentLimitsId == GuidReimbursementsLimitId);
            return result;
        }

        public async Task<ReimburshmentLimits> ReimbursementLimitUpdate(ReimburshmentLimits reimburshmentLimits)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(reimburshmentLimits).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return reimburshmentLimits;
        }

        public async Task<bool> DeleteReimbursementLimit(Guid GuidReimbursementsLimitId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var ReimbursementsMaster = await _SD_NemoDbContext.ReimburshmentLimits.FirstOrDefaultAsync(x => x.ReimburshmentLimitsId == GuidReimbursementsLimitId);
            var result = _SD_NemoDbContext.ReimburshmentLimits.Remove(ReimbursementsMaster);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        //Reimburshment Request APis Created by priyanshu on  ....................................................x...................................................x............................x

        public async Task<ReimbursementRequest> CreateReimbursementRequest(ReimbursementRequest reimbursementRequest)
        {
            using var _SD_NemoDbContext = GetDbContext();
            Log.Information("Entering  CreateReimbursementRequest in DL:{ReimbursementRequest}", reimbursementRequest);
            var result = await _SD_NemoDbContext.AddAsync(reimbursementRequest);
            await _SD_NemoDbContext.SaveChangesAsync();
            Log.Information("Exiting  CreateReimbursementRequest in DL:{ReimbursementRequest}", reimbursementRequest);
            return reimbursementRequest;
        }

        public List<ReimbursementRequest> GetReimbursementRequest()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ReimbursementRequests
                .Include(L => L.ReimburshmentLimits)
                .Include(L => L.ReimburshmentMaster)
                .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.Department)
                .Include(E => E.EmployeeBasicDetail).ThenInclude(M => M.Manager)
                .ToList();
        }

        public List<ReimbursementRequest> ReimbursementRequestList(Guid EmployeeID)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ReimbursementRequests.Where(x => x.EmployeeId == EmployeeID)
                .Include(L => L.ReimburshmentLimits)
                .Include(L => L.ReimburshmentMaster)
                .Include(E => E.EmployeeBasicDetail).ThenInclude(M => M.Manager)
                .ToList();
        }

        public async Task<ReimbursementRequest> ReimbursementRequestById(Guid GuidReimbursementsRequestId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.ReimbursementRequests.Include(L => L.ReimburshmentLimits).Include(E => E.EmployeeBasicDetail).Include(R => R.ReimburshmentMaster)
               .FirstOrDefaultAsync(x => x.ReimbursementRequestId == GuidReimbursementsRequestId);
            return result;
        }

        public async Task<ReimbursementRequest> ReimbursementRequestUpdate(ReimbursementRequest reimbursementRequest)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(reimbursementRequest).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return reimbursementRequest;
        }

        public async Task<bool> DeleteReimbursementRequest(Guid GuidReimbursementsRequestId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var ReimbursementsMaster = await _SD_NemoDbContext.ReimbursementRequests.FirstOrDefaultAsync(x => x.ReimbursementRequestId == GuidReimbursementsRequestId);
            var result = _SD_NemoDbContext.ReimbursementRequests.Remove(ReimbursementsMaster);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        //Reimburshment Request Status APis Created by priyanshu on  ....................................................x...................................................x............................x

        public async Task<ReimbursementRequestStatus> CreateReimbursementRequestStatus(ReimbursementRequestStatus reimbursementRequestStatus)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(reimbursementRequestStatus);
            await _SD_NemoDbContext.SaveChangesAsync();
            return reimbursementRequestStatus;
        }


        public async Task<bool> UpdateColumnReimbursmentRequest(Guid id, string? newValue)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var entity = await _SD_NemoDbContext.ReimbursementRequests.FirstOrDefaultAsync(e => e.ReimbursementRequestId == id);
            if (entity == null)
            {
                return false; // Entity not found
            }

            // Update the specific column
            entity.Status = newValue;

            // Save changes
            _SD_NemoDbContext.Entry(entity).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return true;
        }

        public List<ReimbursementRequestStatus> ReimbursementRequestStatusList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ReimbursementRequestStatuses.Include(E => E.EmployeeBasicDetail)
                .ToList();
        }

        public async Task<List<ReimbursementRequest>> GetReimbursementRequestsByManagerIdAsync(Guid managerId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var reimbursementRequests = await _SD_NemoDbContext.ReimbursementRequests
                 .Include(L => L.ReimburshmentLimits)
                  .Include(L => L.ReimburshmentMaster)
                .Include(r => r.EmployeeBasicDetail) // To get Employee details
                .Where(r => r.EmployeeBasicDetail.ManagerId == managerId)
                .ToListAsync();

            return reimbursementRequests;
        }

        public async Task<List<ReimbursementRequestStatus>> GetApprovedListbyManagerId(Guid managerId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var reimbursementRequests = await _SD_NemoDbContext.ReimbursementRequestStatuses.Where(r => r.EmployeeId == managerId)
                 .Include(L => L.ReimburshmentLimits)
                 .Include(L => L.ReimbursementRequest).ThenInclude(E => E.EmployeeBasicDetail)
                 .Include(L => L.ReimbursementRequest).ThenInclude(E => E.ReimburshmentMaster).AsNoTracking()
                .ToListAsync();

            return reimbursementRequests;
        }


        public async Task<ReimbursementRequestStatus> ReimbursementRequestStatusById(Guid ReimbursementsRequestStatusId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.ReimbursementRequestStatuses.FindAsync(ReimbursementsRequestStatusId);
            return result;
        }

        public async Task<ReimbursementRequestStatus> ReimbursementRequesStatustUpdate(ReimbursementRequestStatus reimbursementRequestStatus)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(reimbursementRequestStatus).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return reimbursementRequestStatus;
        }

        public async Task<bool> DeleteReimbursementRequestStatus(Guid ReimbursementsRequestStatusId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var ReimbursementsStatusMaster = await _SD_NemoDbContext.ReimbursementRequestStatuses.FirstOrDefaultAsync(x => x.ReimbursementRequestStatusId == ReimbursementsRequestStatusId);
            var result = _SD_NemoDbContext.ReimbursementRequestStatuses.Remove(ReimbursementsStatusMaster);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
