using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class FaceRepository_DL : IFaceRepository_DL
    {
        private readonly SD_NemoDbContext _context;

        public FaceRepository_DL(SD_NemoDbContext context)
        {
            _context = context;
        }

        public async Task SaveFaceAsync(EmployeeFaceDetail detail)
        {
            var existing = await _context.EmployeeFaceDetails
                .FirstOrDefaultAsync(f => f.EmployeeId == detail.EmployeeId);

            if (existing != null)
            {
                existing.FaceDescriptor = detail.FaceDescriptor;
                existing.EmployeeAttendanceSouceId = detail.EmployeeAttendanceSouceId;
                existing.EmployeeAttendanceSouceId = detail.EmployeeAttendanceSouceId;
                // existing.ShiftId = detail.ShiftId; // Removed from model
                _context.EmployeeFaceDetails.Update(existing);
            }
            else
            {
                await _context.EmployeeFaceDetails.AddAsync(detail);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<EmployeeFaceDetail>> GetKioskDataAsync()
        {
            return await _context.EmployeeFaceDetails
                .Include(f => f.EmployeeBasicDetail)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
