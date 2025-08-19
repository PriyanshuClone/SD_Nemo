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

    }
}
