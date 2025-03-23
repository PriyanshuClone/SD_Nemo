using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using Serilog;

namespace SD.Nemo.DAL.Repositories
{
    public class AttendenceSource_DL : IAttendenceSource_DL
    {
        private readonly ITenantDbContextFactory _context;

        public AttendenceSource_DL(ITenantDbContextFactory dbContextFactory)
        {
            _context = dbContextFactory;
        }


        private SD_NemoDbContext GetDbContext() => _context.CreateDbContext();
        public async Task AddAttendenceAsync(AttendenceSource attendence)
        {
            using var _context = GetDbContext();
            Log.Information("Entering AddAttendenceAsync in DAL: {@AttendenceSource}", attendence);
            await _context.AttendenceSources.AddAsync(attendence);
            await _context.SaveChangesAsync();
            Log.Information("Exiting AddAttendenceAsync in DAL", attendence);

        }


        public async Task<AttendenceSource> GetByNameAsync(string name)
        {
            using var _context = GetDbContext();
            var unique= await _context.AttendenceSources
                .FirstOrDefaultAsync(a => a.Name == name);
            return unique;
        }

        public async Task DeleteAttendenceAsync(Guid id)
        {
            using var _context = GetDbContext();
            var attendence = await _context.AttendenceSources.FindAsync(id);
            if (attendence != null)
            {
                _context.AttendenceSources.Remove(attendence);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<AttendenceSource> GetAttendenceByIdAsync(Guid id)
        {
            using var _context = GetDbContext();
            var data = await _context.AttendenceSources.FindAsync(id);          
            return data;
        }

        public async Task<IEnumerable<AttendenceSource>> GetAttendencesAsync()
        {
            using var _context = GetDbContext();
            Log.Information("Entering GetAttendencesAsync  in DAl from the database.");
            var data = await _context.AttendenceSources.ToListAsync();
            Log.Information("Successfully retrieved {Count} data from repository.", data.Count());
            Log.Information("Exiting GetAttendencesAsync in DAL", data);
            return data;    
        }

        public async Task UpdateAttendenceAsync(AttendenceSource attendence)
        {
            using var _context = GetDbContext();
            _context.AttendenceSources.Update(attendence);
            await _context.SaveChangesAsync();
        }

        //EmployeeMovement DAL Code ---------

        public async Task CreateMovementAsync(EmployeeMovement movement)
        {
            using var _context = GetDbContext();
            await _context.EmployeeMovements.AddAsync(movement);
            await _context.SaveChangesAsync();
        }

        public async Task<List<EmployeeMovement>> GetMovementsByEmployeeIdAsync(Guid employeeId)
        {
            using var _context = GetDbContext();
            return await _context.EmployeeMovements
                                 .Where(em => em.EmployeeId == employeeId)
                                 .Include(em => em.EmployeeBasicDetails)
                                 .ToListAsync();
        }

        public async Task<List<EmployeeMovement>> GetAllMovementsAsync()
        {
            using var _context = GetDbContext();
            return await _context.EmployeeMovements
                                        .Include(em => em.EmployeeBasicDetails)
                                        .Include(em => em.AttendanceSources)
                                        .ToListAsync();
        }

        //Employee movement Register
        public async Task<List<EmployeeMovement>> EmployeeMovemenetRegister()
        {
            using var _context = GetDbContext();
            return await _context.EmployeeMovements
                                       .Include(em => em.EmployeeBasicDetails)
                                       .Include(em => em.AttendanceSources)
                                       .ToListAsync();
        }

        //Employee Daily Summary
        public async Task<List<EmployeeMovement>> EmployeeDailySummary()
        {
            using var _context = GetDbContext();
            var Employee = await _context.EmployeeMovements
                                       .Include(em => em.EmployeeBasicDetails)
                                       .ThenInclude(M => M.Manager)
                                       .Include(em => em.AttendanceSources)
                                       .ToListAsync();
            return Employee;
        }


        public async Task<List<EmployeeMovement>> GetEmployeeMovementsByManagerIdAsync(Guid managerId)
        {
            using var _context = GetDbContext();
            return await _context.EmployeeMovements
                .Include(em => em.EmployeeBasicDetails) 
                .ThenInclude(ebd => ebd.Manager) 
                .Include(em => em.AttendanceSources) 
                .Where(em => em.EmployeeBasicDetails.ManagerId == managerId) 
                .ToListAsync();
        }

        public async Task AddholidayMaster(HolidayMaster master)
        {
            using var _context = GetDbContext();
            await _context.HolidayMasters.AddAsync(master);
            await _context.SaveChangesAsync();
        }

        public async Task<HolidayMaster> GetAllmasterbyid(Guid id)
        {
            using var _context = GetDbContext();
            return await _context.HolidayMasters.FindAsync(id);
        }

        public async Task<IEnumerable<HolidayMaster>> GetAlHolidayMAsterAsync()
        {
            using var _context = GetDbContext();
            return await _context.HolidayMasters.ToListAsync();
        }

        public async Task UpdateHolidayMasterAsync(HolidayMaster master)
        {
            using var _context = GetDbContext();
            _context.HolidayMasters.Update(master);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteholidayMaster(Guid id)
        {
            using var _context = GetDbContext();
            var master = await _context.HolidayMasters.FindAsync(id);
            if (master != null)
            {
                _context.HolidayMasters.Remove(master);
                await _context.SaveChangesAsync();
            }
        }

        //RegularizationType Master

        public async Task AddRegularizationTypeMaster(RegularizationTypeMaster master)
        {
            using var _context = GetDbContext();
            await _context.RegularizationTypeMasters.AddAsync(master);
            await _context.SaveChangesAsync();
        }

        public async Task<List<RegularizationTypeMaster>> GetRegularizationTypeMaster()
        {
            using var _context = GetDbContext();
            var master = await _context.RegularizationTypeMasters
                                       //.Include(em => em.EmployeeBasicDetails)                                     
                                       .ToListAsync();
            return master;  
        }


        //AttendanceRegularizationRequest

        public async Task AddRegularizationRequest(AttendanceRegularizationRequest Request)
        {
            using var _context = GetDbContext();
            if (string.IsNullOrEmpty(Request.RequestStatus))
            {
                Request.RequestStatus = "Pending";
                
            }
            await _context.AttendanceRegularizationRequests.AddAsync(Request);
            await _context.SaveChangesAsync();
        }

        //AttendencemoduleSetup

        public async Task AddAttendanceSetupAsync(TblAttendenceModuleSetup setup)
        {
            using var _context = GetDbContext();
            await _context.AttendenceModuleSetups.AddAsync(setup);
            await _context.SaveChangesAsync();
        }

        public async Task<List<TblAttendenceModuleSetup>> GetAllAttendanceSetupsAsync()
        {
            using var _context = GetDbContext();
            var setup= await _context.AttendenceModuleSetups
                .Include(a => a.Weeklyoffs) 
                .ToListAsync();
            return setup;
        }

        //Leave Master--------
        public async Task AddLeaveMasterAsync(TblLeaveTypeMaster leave)
        {
            using var _context = GetDbContext();
            await _context.LeaveTypeMasters.AddAsync(leave);
            await _context.SaveChangesAsync();
        }


        public async Task<List<TblLeaveTypeMaster>> GetAllLeaveMasterAsync()
        {
            using var _context = GetDbContext();
            var leave = await _context.LeaveTypeMasters
                .Include(em => em.EmployeeBasicDetails)
                .ToListAsync();           
            return leave;
        }

        public async Task<TblLeaveTypeMaster> GetAllLeaveMasterbyid(int id)
        {
            using var _context = GetDbContext();
            var data= await _context.LeaveTypeMasters.FindAsync(id);
            return data;
        }

        public async Task UpdateLeaveMasterAsync(TblLeaveTypeMaster master)
        {
            using var _context = GetDbContext();
            _context.LeaveTypeMasters.Update(master);
            await _context.SaveChangesAsync();
        }


        //leave SettingMaster
        public async Task AddLeaveSettingMasterAsync(TblLeaveSettingMaster Master)
        {
            using var _context = GetDbContext();
            await _context.LeaveSettingMasters.AddAsync(Master);
            await _context.SaveChangesAsync();
        }


        public async Task<List<TblLeaveSettingMaster>> GetAllLeaveSettingMasterAsync()
        {
            using var _context = GetDbContext();
            var leavemaster = await _context.LeaveSettingMasters
                .ToListAsync();
            return leavemaster;
        }


        public async Task UpdateLeaveSettingMasterAsync(TblLeaveSettingMaster Master)
        {
            using var _context = GetDbContext();
            _context.LeaveSettingMasters.Update(Master);
            await _context.SaveChangesAsync();
        }

        public async Task<TblLeaveSettingMaster> GetAllLeaveSettingMasterbyid(int id)
        {
            using var _context = GetDbContext();
            var data = await _context.LeaveSettingMasters.FindAsync(id);
            return data;
        }

        public async Task DeleteLeaveSettingMaster(int id)
        {
            using var _context = GetDbContext();
            var data = await _context.LeaveSettingMasters.FindAsync(id);
            if (data != null)
            {
                _context.LeaveSettingMasters.Remove(data);
                await _context.SaveChangesAsync();
            }
        }


        //manager Approvel Screen
        public async Task<List<AttendanceRegularizationRequest>> GetManagerApprovel()
        {
            using var _context = GetDbContext();
            var approve = await _context.AttendanceRegularizationRequests
                .Include(a => a.EmployeeBasicDetails)
                 .ThenInclude(e => e.Manager)
                 .ThenInclude(ctc => ctc.LeaveTypeMasters)                   
                .Include(a => a.RegularizationTypeMasters)   
                .ThenInclude(lv=> lv.LeaveRequestStatuses)
                .ToListAsync();
            return approve;
        }

       
        //Employee  Dashboard/
        public async Task<List<AttendanceRegularizationRequest>> GetAlllEmployeeDashboard()
        {
            using var _context = GetDbContext();
            var approve = await _context.AttendanceRegularizationRequests
                 .Include(a => a.EmployeeBasicDetails)
                 .ThenInclude(e => e.Manager)
                 .ThenInclude(ctc => ctc.LeaveTypeMasters)                 
                 .Include(a => a.RegularizationTypeMasters)
                 .ThenInclude(lv=> lv.LeaveRequestStatuses)
                 .ToListAsync();
            return approve;
        }

        //leaveRequestStatus
        public async Task AddLeaveRequestAsync(LeaveRequestStatus status)
        {
            using var _context = GetDbContext();
            await _context.LeaveRequestStatuses.AddAsync(status);
            await _context.SaveChangesAsync();
        }

    }
}
