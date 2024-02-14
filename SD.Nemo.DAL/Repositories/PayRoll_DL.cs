using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
//using SD.Nemo.DAL.Migrations;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class PayRoll_DL : IPayRoll_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public PayRoll_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        // EmployeeEsiDetails

        public async Task<EmployeeEsiDetail> CreateEmployeeEsiDetail(EmployeeEsiDetail employeeEsiDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeEsiDetail);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeEsiDetail;
        }

        public List<EmployeeEsiDetail> EmployeeEsiDetailsList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeEsiDetails.ToList();
        }

        public async Task<EmployeeEsiDetail> EmployeeEsiDetailsById(Guid GuidEmployeeEsiDetailsId)
        {
            var result = await _SD_NemoDbContext.EmployeeEsiDetails.FindAsync(GuidEmployeeEsiDetailsId);
            return result;
        }

        public async Task<EmployeeEsiDetail> EmployeeEsiDetailUpdate(EmployeeEsiDetail employeeEsiDetail)
        {
            _SD_NemoDbContext.Entry(employeeEsiDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeEsiDetail;
        }

        public async Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeEsiDetailsId)
        {
            var EmployeeEsiDetailDelete = await _SD_NemoDbContext.EmployeeEsiDetails.FirstOrDefaultAsync(x => x.GuidEmployeeEsiDetailId == GuidEmployeeEsiDetailsId);
            var result = _SD_NemoDbContext.EmployeeEsiDetails.Remove(EmployeeEsiDetailDelete);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        // EmployeeCtc

        public async Task<EmployeeCtc> CreateEmployeeCtc(EmployeeCtc employeeCtc)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeCtc);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeCtc;
        }

        public List<EmployeeCtc> EmployeeCtcList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeCtcs.ToList();
        }

        public async Task<EmployeeCtc> EmployeeCtcById(Guid GuidEmployeeCtcId)
        {
            var result = await _SD_NemoDbContext.EmployeeCtcs.FindAsync(GuidEmployeeCtcId);

            return result;
        }

        public async Task<EmployeeCtc> EmployeeCtcUpdate(EmployeeCtc employeeCtc)
        {
            _SD_NemoDbContext.Entry(employeeCtc).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeCtc;
        }

        public async Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeCtcId)
        {
            var EmployeeCtcDelete = await _SD_NemoDbContext.EmployeeCtcs.FirstOrDefaultAsync(x => x.EmployeeCtcId == GuidEmployeeCtcId);
            var result = _SD_NemoDbContext.EmployeeCtcs.Remove(EmployeeCtcDelete);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // EmployeeCtcDetail

        public async Task<EmployeeCtcDetail> CreateEmployeeCtcDetail(EmployeeCtcDetail employeeCtcDetail)
        {
            EmployeeCtcDetail data = await _SD_NemoDbContext.EmployeeCtcDetails.Include(C => C.EmployeeCtc).FirstOrDefaultAsync(x => x.CtcDetailsId == employeeCtcDetail.CtcDetailsId);
            var result = await _SD_NemoDbContext.AddAsync(data);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeCtcDetail;
        }

        public List<EmployeeCtcDetail> EmployeeCtcDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeCtcDetails.ToList();
        }

        public async Task<EmployeeCtcDetail> EmployeeCtcDetailById(Guid GuidEmployeeId)
        {
            //var result = (from ctc in _SD_NemoDbContext.EmployeeCtcDetails
            //              join ctcdetail in _SD_NemoDbContext.EmployeeCtcs on ctc.EmployeeCtcId equals ctcdetail.EmployeeCtcId
            //              select ctc).ToList;
            var result = await _SD_NemoDbContext.EmployeeCtcDetails.Include(C => C.EmployeeCtc).FirstOrDefaultAsync(x => x.CtcDetailsId == GuidEmployeeId);

            return result;
        }

        public async Task<EmployeeCtcDetail> EmployeeCtcDetailUpdate(EmployeeCtcDetail employeeCtcDetail)
        {
            _SD_NemoDbContext.Entry(employeeCtcDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeCtcDetail;
        }

        public async Task<bool> DeleteEmployeeCtcDetail(Guid GuidEmployeeId)
        {
            var EmployeeCtcDelete = await _SD_NemoDbContext.EmployeeCtcDetails.FirstOrDefaultAsync(x => x.EmployeeCtcId == GuidEmployeeId);
            var result = _SD_NemoDbContext.EmployeeCtcDetails.Remove(EmployeeCtcDelete);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // Employee Allowed Leaves

        public async Task<EmployeeAllowedLeaves> CreateEmployeeAllowedLeaves(EmployeeAllowedLeaves employeeAllowedLeaves)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeAllowedLeaves);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeAllowedLeaves;
        }

        public List<EmployeeAllowedLeaves> EmployeeAllowedLeavesList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeAllowedLeaves.ToList();
        }

        public async Task<EmployeeAllowedLeaves> EmployeeAllowedLeavesById(Guid employeeAllowedLeavesId)
        {
            var result = await _SD_NemoDbContext.EmployeeAllowedLeaves.FindAsync(employeeAllowedLeavesId);

            return result;
        }

        public async Task<EmployeeAllowedLeaves> EmployeeAllowedLeavesUpdate(EmployeeAllowedLeaves employeeAllowedLeaves)
        {
            _SD_NemoDbContext.Entry(employeeAllowedLeaves).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeAllowedLeaves;
        }

        public async Task<bool> DeleteEmployeeAllowedLeaves(Guid employeeAllowedLeavesId)
        {
            var EmployeeAllowedLeaves = await _SD_NemoDbContext.EmployeeAllowedLeaves.FirstOrDefaultAsync(x => x.EmployeeAllowedLeavesId == employeeAllowedLeavesId);
            var result = _SD_NemoDbContext.EmployeeAllowedLeaves.Remove(EmployeeAllowedLeaves);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // Employee Leaves Taken


        public async Task<EmployeeLeavesTaken> CreateEmployeeLeavesTaken(EmployeeLeavesTaken employeeLeavesTaken)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeLeavesTaken);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeLeavesTaken;
        }

        public List<EmployeeLeavesTaken> EmployeeLeavesTakenList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeLeavesTakens.ToList();
        }

        public async Task<EmployeeLeavesTaken> EmployeeLeavesTakenById(Guid employeeLeavesTakenId)
        {
            var result = await _SD_NemoDbContext.EmployeeLeavesTakens.FindAsync(employeeLeavesTakenId);

            return result;
        }

        public async Task<EmployeeLeavesTaken> EmployeeLeavesTakenUpdate(EmployeeLeavesTaken employeeLeavesTaken)
        {
            _SD_NemoDbContext.Entry(employeeLeavesTaken).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeLeavesTaken;
        }

        public async Task<bool> DeleteEmployeeLeavesTaken(Guid employeeLeavesTakenId)
        {
            var EmployeeLeavesTaken = await _SD_NemoDbContext.EmployeeLeavesTakens.FirstOrDefaultAsync(x => x.EmployeeLeavesTakenId == employeeLeavesTakenId);
            var result = _SD_NemoDbContext.EmployeeLeavesTakens.Remove(EmployeeLeavesTaken);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
