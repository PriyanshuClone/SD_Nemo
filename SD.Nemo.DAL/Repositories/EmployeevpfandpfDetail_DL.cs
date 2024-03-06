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
    public class EmployeevpfandpfDetail_DL : IEmployeevpfandpfDetail_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public EmployeevpfandpfDetail_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<EmployeeVpfDetail> CreateEmployeeVpfDetail(EmployeeVpfDetail employeeVpfDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeVpfDetail);
            _SD_NemoDbContext.SaveChanges();
            return employeeVpfDetail;
        }

        public List<EmployeeVpfDetail> EmployeeVpfDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeVpfDetails.ToList();
        }


        public List<EmployeeVpfDetail> EmployeeVpfDetailListbyEmployeeId(Guid EmployeeId)
        {
            var employeeVpfDetail = _SD_NemoDbContext.EmployeeVpfDetails.Where(x => x.EmployeeId == EmployeeId).ToList();
            return employeeVpfDetail;
        }



        public async Task<EmployeeVpfDetail> EmployeeVpfDetailById(Guid guidEmployeeVpfDetailId)
        {

            var EmployeeVpfDetaildto = await _SD_NemoDbContext.EmployeeVpfDetails.FindAsync(guidEmployeeVpfDetailId);
          
            return EmployeeVpfDetaildto;

        }
        public async Task<EmployeeVpfDetail> EmployeeVpfDetailUpdate(EmployeeVpfDetail employeeVpfDetail)
        {
            _SD_NemoDbContext.Entry(employeeVpfDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
          
            return employeeVpfDetail;
        }

        public async Task<bool> DeleteEmployeeVpfDetail(Guid guidEmployeeVpfDetailId)
        {
            var employeeVpfDetailToDelet = await _SD_NemoDbContext.EmployeeVpfDetails.FirstOrDefaultAsync(x => x.Id == guidEmployeeVpfDetailId);
            var result = _SD_NemoDbContext.EmployeeVpfDetails.Remove(employeeVpfDetailToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        ////EmployeePfDetail...............x............................x.....................x.....................x..........................x



        public async Task<EmployeePfDetail> CreateEmployeePfDetail(EmployeePfDetail employeePfDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeePfDetail);
            _SD_NemoDbContext.SaveChanges();
            return employeePfDetail;
        }

        public List<EmployeePfDetail> EmployeePfDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeePfDetails.ToList();
        }


        public List<EmployeePfDetail> EmployeePfDetailListbyEmployeeId(Guid EmployeeId)
        {
            var employeePfDetail = _SD_NemoDbContext.EmployeePfDetails.Where(x => x.EmployeeId == EmployeeId).ToList();
            return employeePfDetail;
        }


        public async Task<EmployeePfDetail> EmployeePfDetailById(Guid guidEmployeePfDetailId)
        {

            var employeePfDetail = await _SD_NemoDbContext.EmployeePfDetails.FindAsync(guidEmployeePfDetailId);

            return employeePfDetail;

        }
        public async Task<EmployeePfDetail> EmployeePfDetailUpdate(EmployeePfDetail employeePfDetail)
        {
            _SD_NemoDbContext.Entry(employeePfDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeePfDetail;
        }

        public async Task<bool> DeleteEmployeePfDetail(Guid guidEmployeePfDetailId)
        {
            var employeePfDetailToDelet = await _SD_NemoDbContext.EmployeePfDetails.FirstOrDefaultAsync(x => x.Id == guidEmployeePfDetailId);
            var result = _SD_NemoDbContext.EmployeePfDetails.Remove(employeePfDetailToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



    }
}
