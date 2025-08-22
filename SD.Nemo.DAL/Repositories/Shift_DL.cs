using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class Shift_DL : IShift_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Shift_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }

        public async Task<Shift> CreateShift(Shift shift)
        {
            var result = await _SD_NemoDbContext.AddAsync(shift);
            _SD_NemoDbContext.SaveChanges();
            return shift;
        }

        public List<Shift> ShiftList()
        {
            var result = _SD_NemoDbContext;
            return result.Shifts.ToList();
        }

        public async Task<Shift> ShiftById(Guid ShiftID)
        {

            var shiftMaster = await _SD_NemoDbContext.Shifts.FindAsync(ShiftID);

            return shiftMaster;

        }





        public async Task<Shift> ShiftUpdate(Shift shift)
        {
            _SD_NemoDbContext.Entry(shift).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return shift;
        }

        public async Task<bool> DeleteShift(Guid ShiftID)
        {
            var shift = await _SD_NemoDbContext.Shifts.FirstOrDefaultAsync(x => x.ShiftID == ShiftID);
            var result = _SD_NemoDbContext.Shifts.Remove(shift);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //shiftAllocation..............x...................................x....................................x.................................x...........................x

        public async Task<ShiftAllocation> CreateShiftAllocation(ShiftAllocation shift)
        {
            var result = await _SD_NemoDbContext.AddAsync(shift);
            _SD_NemoDbContext.SaveChanges();
            return shift;
        }

        public List<ShiftAllocation> ShiftAllocationList()
        {
            var result = _SD_NemoDbContext;
            return result.ShiftAllocations.Include(e=>e.EmployeeBasicDetail).Include(s=>s.Shift)
                .ToList();
        }

        public async Task<ShiftAllocation> ShiftAllocationById(Guid ShiftID)
        {

            var shiftMaster = await _SD_NemoDbContext.ShiftAllocations
                .Include(e => e.EmployeeBasicDetail).Include(s => s.Shift)
             .FirstOrDefaultAsync(x => x.ShiftAllocationID == ShiftID);
            return shiftMaster;

        }





        public async Task<ShiftAllocation> ShiftAllocationUpdate(ShiftAllocation shiftAllocation)
        {
            _SD_NemoDbContext.Entry(shiftAllocation).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return shiftAllocation;
        }

        public async Task<bool> DeleteShiftAllocation(Guid ShiftID)
        {
            var shift = await _SD_NemoDbContext.ShiftAllocations.FirstOrDefaultAsync(x => x.ShiftAllocationID == ShiftID);
            var result = _SD_NemoDbContext.ShiftAllocations.Remove(shift);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




        //shiftChange..............x...................................x....................................x.................................x...........................x

        public async Task<ShiftChangeAndSwap> CreateShiftChange(ShiftChangeAndSwap shift)
        {
            var result = await _SD_NemoDbContext.AddAsync(shift);
            _SD_NemoDbContext.SaveChanges();
            return shift;
        }

        public List<ShiftChangeAndSwap> ShiftChangeList(Guid EmployeeID)
        {
            var result = _SD_NemoDbContext;
            return result.ShiftChangeAndSwaps
                 .Include(s => s.CurrentShift).Include(s => s.RequestShiftID)
                                .Include(s => s.RequestShiftID)
                .Where(x => x.RequestEmployeeID == EmployeeID)
                .ToList();
        }

        public async Task<ShiftChangeAndSwap> ShiftChangeById(Guid shiftID)
        {

            var shiftMaster = await _SD_NemoDbContext.ShiftChangeAndSwaps
                .Include(s=>s.CurrentShift).Include(s => s.RequestShiftID)
                                .Include(s => s.RequestShiftID)

                 .FirstOrDefaultAsync(x => x.ShiftChangeAndSwapId == shiftID);

            return shiftMaster;

        }





        public async Task<ShiftChangeAndSwap> ShiftChangeUpdate(ShiftChangeAndSwap shiftChangeAndSwap)
        {
            _SD_NemoDbContext.Entry(shiftChangeAndSwap).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return shiftChangeAndSwap;
        }

        public async Task<bool> DeleteShiftChange(Guid ShiftChangeID)
        {
            var shift = await _SD_NemoDbContext.ShiftChangeAndSwaps.FirstOrDefaultAsync(x => x.ShiftChangeAndSwapId == ShiftChangeID);
            var result = _SD_NemoDbContext.ShiftChangeAndSwaps.Remove(shift);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //branchOvertime..................x.....................................x............................................x............................................x


        public async Task<BranchOvertimeSetting> CreateBranchOverTimeSetting(BranchOvertimeSetting shift)
        {
            var result = await _SD_NemoDbContext.AddAsync(shift);
            _SD_NemoDbContext.SaveChanges();
            return shift;
        }

        public List<BranchOvertimeSetting> BranchOverTimeSettingList()
        {
            var result = _SD_NemoDbContext;
            return result.BranchOvertimeSettings.ToList();
        }

        public async Task<BranchOvertimeSetting> BranchOverTimeSettingById(Guid BranchOvertimeSettingID)
        {

            var shiftMaster = await _SD_NemoDbContext.BranchOvertimeSettings.FindAsync(BranchOvertimeSettingID);

            return shiftMaster;

        }





        public async Task<BranchOvertimeSetting> BranchOverTimeSettingUpdate(BranchOvertimeSetting shift)
        {
            _SD_NemoDbContext.Entry(shift).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return shift;
        }

        public async Task<bool> DeleteBranchOverTimeSetting(Guid BranchOvertimeSettingID)
        {
            var shift = await _SD_NemoDbContext.BranchOvertimeSettings.FirstOrDefaultAsync(x => x.BranchOvertimeSettingID == BranchOvertimeSettingID);
            var result = _SD_NemoDbContext.BranchOvertimeSettings.Remove(shift);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
