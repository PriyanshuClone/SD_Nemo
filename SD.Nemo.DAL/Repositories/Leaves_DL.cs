using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class Leaves_DL : ILeaves_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Leaves_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }

        // Leaves Policy
        public async Task<LeavesPolicy> CreateLeavesPolicy(LeavesPolicy leavesPolicy)
        {
            var result = await _SD_NemoDbContext.AddAsync(leavesPolicy);
            await _SD_NemoDbContext.SaveChangesAsync();
            return leavesPolicy;
        }

        public List<LeavesPolicy> LeavesPolicyList()
        {
            var result = _SD_NemoDbContext;
            return result.LeavesPolicies.ToList();
        }

        public async Task<LeavesPolicy> LeavesPolicyById(Guid leavesPolicyId)
        {
            var result = await _SD_NemoDbContext.LeavesPolicies.FindAsync(leavesPolicyId);

            return result;
        }

        public async Task<LeavesPolicy> LeavesPolicyUpdate(LeavesPolicy leavesPolicy)
        {
            _SD_NemoDbContext.Entry(leavesPolicy).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return leavesPolicy;
        }

        public async Task<bool> DeleteLeavesPolicy(Guid leavesPolicyId)
        {
            var LeavesPolicy = await _SD_NemoDbContext.LeavesPolicies.FirstOrDefaultAsync(x => x.LeavesPolicyId == leavesPolicyId);
            var result = _SD_NemoDbContext.LeavesPolicies.Remove(LeavesPolicy);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // Leaves Type

        public async Task<LeavesType> CreateLeavesType(LeavesType leavesType)
        {
            var result = await _SD_NemoDbContext.AddAsync(leavesType);
            await _SD_NemoDbContext.SaveChangesAsync();
            return leavesType;
        }

        public List<LeavesType> LeavesTypeList()
        {
            var result = _SD_NemoDbContext;
            return result.LeavesTypes.ToList();
        }

        public async Task<LeavesType> LeavesTypeById(Guid leavesTypeId)
        {
            var result = await _SD_NemoDbContext.LeavesTypes.FindAsync(leavesTypeId);

            return result;
        }

        public async Task<LeavesType> LeavesTypeUpdate(LeavesType leavesType)
        {
            _SD_NemoDbContext.Entry(leavesType).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return leavesType;
        }

        public async Task<bool> DeleteLeavesType(Guid leavesTypeId)
        {
            var LeavesType = await _SD_NemoDbContext.LeavesTypes.FirstOrDefaultAsync(x => x.LeavesTypeId == leavesTypeId);
            var result = _SD_NemoDbContext.LeavesTypes.Remove(LeavesType);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
