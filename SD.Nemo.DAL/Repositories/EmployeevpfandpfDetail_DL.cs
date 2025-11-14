using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using Serilog;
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
        //public async Task<EmployeeVpfDetail> EmployeeVpfDetailUpdate(EmployeeVpfDetail employeeVpfDetail)
        //{
        //    _SD_NemoDbContext.Entry(employeeVpfDetail).State = EntityState.Modified;
        //    await _SD_NemoDbContext.SaveChangesAsync();
          
        //    return employeeVpfDetail;
        //}

        public async Task<EmployeeVpfDetail> EmployeeVpfDetailUpdate(EmployeeVpfDetail employeeVpfDetail)
        {
            Log.Information("Entering EmployeeVpfDetailUpdate for EmployeeVpfDetail: {EmployeeVpfDetail}", employeeVpfDetail);

            var existingData = await _SD_NemoDbContext.EmployeeVpfDetails
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == employeeVpfDetail.Id);

            if (existingData == null)
            {
                Log.Warning("No existing EmployeeVpfDetail found for ID: {EmployeeVpfDetailId}", employeeVpfDetail.Id);
                return null;
            }

            var options = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
                WriteIndented = true
            };

            var beforeData = System.Text.Json.JsonSerializer.Serialize(existingData, options);

            _SD_NemoDbContext.Entry(employeeVpfDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            var afterData = System.Text.Json.JsonSerializer.Serialize(employeeVpfDetail, options);

            var audit = new Audit_Employeevpfdetail
            {
                Employeevpfdetailid = Guid.NewGuid(),
                Id = employeeVpfDetail.Id,
                EmployeeId = employeeVpfDetail.EmployeeId,
                EmployeeVpfEffectiveDate = employeeVpfDetail.EmployeeVpfEffectiveDate,
                EmployeeVpfFixedOrPercent = employeeVpfDetail.EmployeeVpfFixedOrPercent,
                EmployeeVpfAmount = employeeVpfDetail.EmployeeVpfAmount,
                EmployeeVpfPercent = employeeVpfDetail.EmployeeVpfPercent,
                ActionType = "UPDATE",
                BeforeData = beforeData,
                AfterData = afterData,
                ChangedBy = Environment.UserName,
                ChangedDate = DateTime.Now
            };

            await _SD_NemoDbContext.Audit_Employeevpfdetails.AddAsync(audit);
            await _SD_NemoDbContext.SaveChangesAsync();

            Log.Information("Exiting EmployeeVpfDetailUpdate successfully for EmployeeVpfDetail: {EmployeeVpfDetail}", employeeVpfDetail);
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


        public async Task<List<Audit_Employeevpfdetail>> GetAudit_EmployeevpfdetailAsync()
        {
            var data = await _SD_NemoDbContext.Audit_Employeevpfdetails
                .AsNoTracking()
                .ToListAsync();
            return data;
        }


        public async Task<List<Audit_Employeevpfdetail>> GetAudit_EmployeevpfdetailbyidAsync(Guid Id)
        {
            var data = await _SD_NemoDbContext.Audit_Employeevpfdetails
                .AsNoTracking()
                .Where(x => x.Id == Id)
                .ToListAsync();
            return data;
        }



        public async Task<List<Audit_EmployeeCTC>> GetAudit_Audit_EmployeeCtcIdAsync(Guid id)
        {
            var data = await _SD_NemoDbContext.Audit_EmployeeCTCs
                .AsNoTracking()
                .Where(x => x.EmployeeCtcId == id)
                .ToListAsync();
            return data;
        }



        public async Task<List<Audit_Employeepfdetail>> GetAudit_EmployeepfdetailAsync()
        {
            var data = await _SD_NemoDbContext.Audit_Employeepfdetails 
                .AsNoTracking()
                .ToListAsync();
            return data;
        }



        public async Task<List<Audit_Employeepfdetail>> GetAudit_Audit_EmployeepfdetailIdAsync(Guid id)
        {
            var data = await _SD_NemoDbContext.Audit_Employeepfdetails
                .AsNoTracking()
                .Where(x => x.Id == id)
                .ToListAsync();
            return data;
        }


        public async Task<List<Audit_EmployeeEsiDetail>> GetAudit_EmployeeEsiDetailAsyncIdAsync(Guid id)
        {
            var data = await _SD_NemoDbContext.Audit_EmployeeEsiDetails
                .AsNoTracking()
                .Where(x => x.Id == id)
                .ToListAsync();
            return data;
        }

        public async Task<List<Audit_Employeevpfdetail>> GetAudit_Audit_EmployeevpfdetailIdAsync(Guid id)
        {
            var data = await _SD_NemoDbContext.Audit_Employeevpfdetails
                .AsNoTracking()
                .Where(x => x.Id == id)
                .ToListAsync();
            return data;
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
        //public async Task<EmployeePfDetail> EmployeePfDetailUpdate(EmployeePfDetail employeePfDetail)
        //{
        //    _SD_NemoDbContext.Entry(employeePfDetail).State = EntityState.Modified;
        //    await _SD_NemoDbContext.SaveChangesAsync();

        //    return employeePfDetail;
        //}


        public async Task<EmployeePfDetail> EmployeePfDetailUpdate(EmployeePfDetail employeePfDetail)
        {
            Log.Information("Entering EmployeePfDetailUpdate for EmployeePfDetail: {EmployeePfDetail}", employeePfDetail);

            var existingData = await _SD_NemoDbContext.EmployeePfDetails
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == employeePfDetail.Id);

            if (existingData == null)
            {
                Log.Warning("No existing EmployeePfDetail found for ID: {EmployeePfDetailId}", employeePfDetail.Id);
                return null;
            }

            var options = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
                WriteIndented = true
            };

            var beforeData = System.Text.Json.JsonSerializer.Serialize(existingData, options);

            _SD_NemoDbContext.Entry(employeePfDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            var afterData = System.Text.Json.JsonSerializer.Serialize(employeePfDetail, options);

            var audit = new Audit_Employeepfdetail
            {
                Audit_EmployeepfdetailID = Guid.NewGuid(),
                Id = employeePfDetail.Id,
                EmployeeId = employeePfDetail.EmployeeId,
                EmployeePfApplicable = employeePfDetail.EmployeePfApplicable,
                EmployeePfEffectiveDate = employeePfDetail.EmployeePfEffectiveDate,
                IncludeEdliInCtcOverruleCompanyValue = employeePfDetail.IncludeEdliInCtcOverruleCompanyValue,
                IncludePfAdminChargesInCtcOverruleCompanyValue = employeePfDetail.IncludePfAdminChargesInCtcOverruleCompanyValue,
                IncludePfEmployerContributionInCtcOverruleCompanyValue = employeePfDetail.IncludePfEmployerContributionInCtcOverruleCompanyValue,
                PfCalculationOn = employeePfDetail.PfCalculationOn,
                PfOverridableEmployee = employeePfDetail.PfOverridableEmployee,
                EmployerContributionCalculate = employeePfDetail.EmployerContributionCalculate,
                EmployeeContributionCalculate = employeePfDetail.EmployeeContributionCalculate,
                Status = employeePfDetail.Status,
                ActionType = "UPDATE",
                BeforeData = beforeData,
                AfterData = afterData,
                ChangedBy = Environment.UserName,
                ChangedDate = DateTime.Now
            };

           await _SD_NemoDbContext.Audit_Employeepfdetails.AddAsync(audit);
            await _SD_NemoDbContext.SaveChangesAsync();

            Log.Information("Exiting EmployeePfDetailUpdate successfully for EmployeePfDetail: {EmployeePfDetail}", employeePfDetail);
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
