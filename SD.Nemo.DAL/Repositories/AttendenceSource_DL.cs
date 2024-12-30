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
    public class AttendenceSource_DL : IAttendenceSource_DL
    {
        private readonly SD_NemoDbContext _context;

        public AttendenceSource_DL(SD_NemoDbContext context)
        {
            _context = context;
        }


        
        public async Task AddAttendenceAsync(AttendenceSource attendence)
        {
            await _context.AttendenceSources.AddAsync(attendence);
            await _context.SaveChangesAsync();
        }

        public async Task<AttendenceSource> GetByNameAsync(string name)
        {
            var unique= await _context.AttendenceSources
                .FirstOrDefaultAsync(a => a.Name == name);
            return unique;
        }

        public async Task DeleteAttendenceAsync(Guid id)
        {
            var attendence = await _context.AttendenceSources.FindAsync(id);
            if (attendence != null)
            {
                _context.AttendenceSources.Remove(attendence);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<AttendenceSource> GetAttendenceByIdAsync(Guid id)
        {
            return await _context.AttendenceSources.FindAsync(id);
        }

        public async Task<IEnumerable<AttendenceSource>> GetAttendencesAsync()
        {
            return await _context.AttendenceSources.ToListAsync();
        }

        public async Task UpdateAttendenceAsync(AttendenceSource attendence)
        {
            _context.AttendenceSources.Update(attendence);
            await _context.SaveChangesAsync();
        }

        //EmployeeMovement DAL Code ---------

        public async Task CreateMovementAsync(EmployeeMovement movement)
        {
            await _context.EmployeeMovements.AddAsync(movement);
            await _context.SaveChangesAsync();
        }

        public async Task<List<EmployeeMovement>> GetMovementsByEmployeeIdAsync(Guid employeeId)
        {
            return await _context.EmployeeMovements
                                 .Where(em => em.EmployeeId == employeeId)
                                 .Include(em => em.EmployeeBasicDetails)
                                 .ToListAsync();
        }

        public async Task<List<EmployeeMovement>> GetAllMovementsAsync()
        {
            return await _context.EmployeeMovements
                                        .Include(em => em.EmployeeBasicDetails)
                                        .Include(em => em.AttendanceSources)
                                        .ToListAsync();
        }

        //Employee movement Register
        public async Task<List<EmployeeMovement>> EmployeeMovemenetRegister()
        {
            return await _context.EmployeeMovements
                                       .Include(em => em.EmployeeBasicDetails)
                                       .Include(em => em.AttendanceSources)
                                       .ToListAsync();
        }

        //Employee Daily Summary
        public async Task<List<EmployeeMovement>> EmployeeDailySummary()
        {
            var Employee = await _context.EmployeeMovements
                                       .Include(em => em.EmployeeBasicDetails)
                                       .ThenInclude(M => M.Manager)
                                       .Include(em => em.AttendanceSources)
                                       .ToListAsync();
            return Employee;
        }



        //public async Task<List<EmployeeBasicDetails>> GetEmployeesByManagerIdAsync(Guid managerId)
        //{
        //    // Manager ka record fetch kar rahe hain
        //    var manager = await _context.EmployeeBasicDetails
        //                    .Where(e => e.EmployeeId == managerId)
        //                    .FirstOrDefaultAsync();

        //    if (manager == null)
        //    {
        //        // Agar manager ka record nahi mila
        //        throw new Exception("Manager not found");
        //    }

        //    // Manager ke under employees ko fetch kar rahe hain
        //    var employeesUnderManager = await _context.EmployeeBasicDetails
        //        .Where(e => e.ManagerId == managerId)
        //        .ToListAsync();

        //    // Agar chahiye to manager ko employees ke list mein add kar sakte hain
        //    employeesUnderManager.Add(manager);

        //    return employeesUnderManager;
        //}



        //////// Holiday Master  


      

        public async Task<List<EmployeeMovement>> GetEmployeeMovementsByManagerIdAsync(Guid managerId)
        {
            return await _context.EmployeeMovements
                .Include(em => em.EmployeeBasicDetails) 
                .ThenInclude(ebd => ebd.Manager) 
                .Include(em => em.AttendanceSources) 
                .Where(em => em.EmployeeBasicDetails.ManagerId == managerId) 
                .ToListAsync();
        }



        //public async Task<List<EmployeeBasicDetail>> GetEmployeeMovementsByManagerIdAsync(Guid managerId)
        //{
        //    return await _context.EmployeeBasicDetails
        //        .Where(e => e.ManagerId == managerId)
        //        .Include(e => e.Manager)
        //        .Include( m=> m.EmployeeMovements)
        //        .ToListAsync();
        //}





        public async Task AddholidayMaster(HolidayMaster master)
        {
            await _context.HolidayMasters.AddAsync(master);
            await _context.SaveChangesAsync();
        }

        public async Task<HolidayMaster> GetAllmasterbyid(Guid id)
        {
            return await _context.HolidayMasters.FindAsync(id);
        }

        public async Task<IEnumerable<HolidayMaster>> GetAlHolidayMAsterAsync()
        {
            return await _context.HolidayMasters.ToListAsync();
        }

        public async Task UpdateHolidayMasterAsync(HolidayMaster master)
        {
            _context.HolidayMasters.Update(master);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteholidayMaster(Guid id)
        {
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
            await _context.RegularizationTypeMasters.AddAsync(master);
            await _context.SaveChangesAsync();
        }

        public async Task<List<RegularizationTypeMaster>> GetRegularizationTypeMaster()
        {
            var master = await _context.RegularizationTypeMasters
                                       //.Include(em => em.EmployeeBasicDetails)                                     
                                       .ToListAsync();
            return master;  
        }


        //AttendanceRegularizationRequest

        public async Task AddRegularizationRequest(AttendanceRegularizationRequest Request)
        {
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
            await _context.AttendenceModuleSetups.AddAsync(setup);
            await _context.SaveChangesAsync();
        }

        public async Task<List<TblAttendenceModuleSetup>> GetAllAttendanceSetupsAsync()
        {
            var setup= await _context.AttendenceModuleSetups
                .Include(a => a.Weeklyoffs) 
                .ToListAsync();
            return setup;
        }

        //Leave Master--------
        public async Task AddLeaveMasterAsync(TblLeaveTypeMaster leave)
        {
            await _context.LeaveTypeMasters.AddAsync(leave);
            await _context.SaveChangesAsync();
        }


        public async Task<List<TblLeaveTypeMaster>> GetAllLeaveMasterAsync()
        {
            var leave = await _context.LeaveTypeMasters
                .Include(em => em.EmployeeBasicDetails)
                .ToListAsync();
            return leave;
        }

        public async Task<TblLeaveTypeMaster> GetAllLeaveMasterbyid(int id)
        {

            var data= await _context.LeaveTypeMasters.FindAsync(id);
            return data;
        }

        public async Task UpdateLeaveMasterAsync(TblLeaveTypeMaster master)
        {
            _context.LeaveTypeMasters.Update(master);
            await _context.SaveChangesAsync();
        }


        //leave SettingMaster
        public async Task AddLeaveSettingMasterAsync(TblLeaveSettingMaster Master)
        {
            await _context.LeaveSettingMasters.AddAsync(Master);
            await _context.SaveChangesAsync();
        }


        public async Task<List<TblLeaveSettingMaster>> GetAllLeaveSettingMasterAsync()
        {
            var leavemaster = await _context.LeaveSettingMasters
                .ToListAsync();
            return leavemaster;
        }


        public async Task UpdateLeaveSettingMasterAsync(TblLeaveSettingMaster Master)
        {
            _context.LeaveSettingMasters.Update(Master);
            await _context.SaveChangesAsync();
        }

        public async Task<TblLeaveSettingMaster> GetAllLeaveSettingMasterbyid(int id)
        {

            var data = await _context.LeaveSettingMasters.FindAsync(id);
            return data;
        }

        public async Task DeleteLeaveSettingMaster(int id)
        {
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
            await _context.LeaveRequestStatuses.AddAsync(status);
            await _context.SaveChangesAsync();
        }


        




    }
}
