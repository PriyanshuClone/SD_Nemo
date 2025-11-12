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
    public class Tax_DL : ITax_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Tax_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        //........................................x.............................................x......................................x........................................x........................x
        public async Task<TDSStandardDeduction> CreateTDSStandardDeduction(TDSStandardDeduction tDSStandardDeduction)
        {
            var result = await _SD_NemoDbContext.AddAsync(tDSStandardDeduction);
            _SD_NemoDbContext.SaveChanges();
            return tDSStandardDeduction;
        }

        public List<TDSStandardDeduction> TDSStandardDeductionList()
        {
            var result = _SD_NemoDbContext;
            return result.TDSStandardDeductions.ToList();
        }

        public async Task<TDSStandardDeduction> TDSStandardDeductionListById(Guid TDSStandardDeductionID)
        {

            var professionalTax = await _SD_NemoDbContext.TDSStandardDeductions.FindAsync(TDSStandardDeductionID);

            return professionalTax;

        }
        public async Task<TDSStandardDeduction> TDSStandardDeductionUpdate(TDSStandardDeduction tDSStandardDeductions)
        {
            _SD_NemoDbContext.Entry(tDSStandardDeductions).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return tDSStandardDeductions;
        }


        //........................................x.............................................x......................................x........................................x........................x
        public async Task<TDSSlabsSetting> CreateTDSSlabsSetting(TDSSlabsSetting tDSStandardDeduction)
        {
            var result = await _SD_NemoDbContext.AddAsync(tDSStandardDeduction);
            _SD_NemoDbContext.SaveChanges();
            return tDSStandardDeduction;
        }

        public List<TDSSlabsSetting> TDSSlabsSettingList()
        {
            var result = _SD_NemoDbContext;
            return result.TDSSlabsSettings.ToList();
        }

        public async Task<TDSSlabsSetting> TDSSlabsSettingListById(Guid TDSSlabsSettingID)
        {

            var professionalTax = await _SD_NemoDbContext.TDSSlabsSettings.FindAsync(TDSSlabsSettingID);

            return professionalTax;

        }
        public async Task<TDSSlabsSetting> TDSSlabsSettingUpdate(TDSSlabsSetting tDSStandardDeductions)
        {
            _SD_NemoDbContext.Entry(tDSStandardDeductions).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return tDSStandardDeductions;
        }

        //public async Task<List<EmployeeDetailTDSResponseDto>> GetEmployeeSalarySummaryAsync(Guid financialYearId)
        //{
        //    var result = await (
        //        from ctc in _SD_NemoDbContext.EmployeeCtcs

        //        join emp in _SD_NemoDbContext.EmployeeBasicDetails
        //            on ctc.EmployeeId equals emp.EmployeeId

        //        join dept in _SD_NemoDbContext.Departments
        //            on emp.DepartmentId equals dept.DepartmentId into deptGroup
        //        from dept in deptGroup.DefaultIfEmpty()

        //        join stat in _SD_NemoDbContext.EmployeeStatutoryIdentityNos
        //            on emp.EmployeeId equals stat.EmployeeId into statGroup
        //        from stat in statGroup.DefaultIfEmpty()

        //        join sal in _SD_NemoDbContext.Salaries
        //            on new { emp.EmployeeId, UtilityFinancialYearId = financialYearId }
        //            equals new { sal.EmployeeId, sal.UtilityFinancialYearId } into salGroup
        //        from sal in salGroup.DefaultIfEmpty()

        //        group new { ctc, emp, dept, sal, stat } by new
        //        {
        //            emp.EmployeeId,
        //            emp.EmployeeFirstName,
        //            emp.EmployeeMiddleName,
        //            emp.EmployeeLastName,
        //            dept.DepartmentName,
        //            ctc.MonthlyCtcAmount,
        //            ctc.CtcAmount,
        //            stat.EmployeePanno
        //        } into grp

        //        select new EmployeeDetailTDSResponseDto
        //        {
        //            EmployeeId = grp.Key.EmployeeId,
        //            Name = (grp.Key.EmployeeFirstName + " " + grp.Key.EmployeeMiddleName + " " + grp.Key.EmployeeLastName).Trim(),
        //            DepartmentName = grp.Key.DepartmentName,
        //            MonthlySalary = grp.Key.MonthlyCtcAmount,
        //            AnnualSalary = grp.Key.CtcAmount,
        //            ActualEarning = grp.Sum(x => x.sal != null ? x.sal.MonthlySalaryNetAmount : 0),
        //            PanNumber = grp.Key.EmployeePanno
        //        }
        //    ).ToListAsync();

        //    return result;
        //}
        public async Task<List<EmployeeDetailTDSResponseDto>> GetEmployeeSalarySummaryAsync(Guid financialYearId)
        {
            var result = await (
                from ctc in _SD_NemoDbContext.EmployeeCtcs
                join emp in _SD_NemoDbContext.EmployeeBasicDetails
                    on ctc.EmployeeId equals emp.EmployeeId
                join dept in _SD_NemoDbContext.Departments
                    on emp.DepartmentId equals dept.DepartmentId into deptGroup
                from dept in deptGroup.DefaultIfEmpty()
                join stat in _SD_NemoDbContext.EmployeeStatutoryIdentityNos
                    on emp.EmployeeId equals stat.EmployeeId into statGroup
                from stat in statGroup.DefaultIfEmpty()
                join sal in _SD_NemoDbContext.Salaries
                    on emp.EmployeeId equals sal.EmployeeId into salGroup
                from sal in salGroup
                    .Where(x => x.UtilityFinancialYearId == financialYearId)
                    .DefaultIfEmpty()

                group new { ctc, emp, dept, sal, stat } by new
                {
                    emp.EmployeeId,
                    emp.EmployeeFirstName,
                    emp.EmployeeMiddleName,
                    emp.EmployeeLastName,
                    dept.DepartmentName,
                    ctc.MonthlyCtcAmount,
                    ctc.CtcAmount,
                    stat.EmployeePanno
                } into grp

                select new EmployeeDetailTDSResponseDto
                {
                    EmployeeId = grp.Key.EmployeeId,
                    Name = (grp.Key.EmployeeFirstName + " " + grp.Key.EmployeeMiddleName + " " + grp.Key.EmployeeLastName).Trim(),
                    DepartmentName = grp.Key.DepartmentName,
                    MonthlySalary = grp.Key.MonthlyCtcAmount,
                    AnnualSalary = grp.Key.CtcAmount,
                    ActualEarning = grp.Sum(x => x.sal != null ? x.sal.MonthlySalaryNetAmount : 0),
                    PanNumber = grp.Key.EmployeePanno
                }
            ).ToListAsync();

            return result;
        }


        public async Task<(Guid Id, decimal? Amount)> GetLatestStandardDeductionAsync()
        {
            var latest = await _SD_NemoDbContext.TDSStandardDeductions
                .OrderByDescending(x => x.EffectiveDate)
                .FirstOrDefaultAsync();

            if (latest == null)
                return (Guid.Empty, 0);

            return (latest.TDSStandardDeductionID, latest.StandardDeductionAmount);
        }

        public async Task<List<TDSSlab>> GetTDSSlabsAsync(Guid standardDeductionId)
        {
            return await _SD_NemoDbContext.TDSSlabsSettings
                .Where(x => x.TDSStandardDeductionID == standardDeductionId && x.Status == 1)
                .OrderBy(x => x.MinAmount)
                .Select(s => new TDSSlab
                {
                    MinAmount = s.MinAmount,
                    MaxAmount = s.MaxAmount,
                    Rate = s.Rate
                }).ToListAsync();
        }
    

         public class TDSSlab
         {
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public decimal? Rate { get; set; }
         }



        public async Task AddHeaderAsync(EmployeeTDSHeader header)
        {
            await _SD_NemoDbContext.EmployeeTDSHeaders.AddAsync(header);
        }

        public async Task AddScheduleAsync(EmployeeTDSSchedule schedule)
        {
            await _SD_NemoDbContext.EmployeeTDSSchedules.AddAsync(schedule);
        }

        public async Task SaveChangesAsync()
        {
            await _SD_NemoDbContext.SaveChangesAsync();
        }


        public async Task<List<EmployeeTDSHeader>> GetHeadersByEmployeeAsync(Guid employeeId)
        {
            return await _SD_NemoDbContext.EmployeeTDSHeaders
                .Include(x => x.EmployeeTDSSchedules)
                .Where(x => x.EmployeeID == employeeId)
                .ToListAsync();
        }


        public async Task<List<EmployeeTDSHeader>> GetHeadersByFinancialYearAsync(Guid financialYearId)
        {
            return await _SD_NemoDbContext.EmployeeTDSHeaders
                .Include(x => x.EmployeeTDSSchedules)
                .Where(x => x.UtilityFinancialYearId == financialYearId)
                .ToListAsync();
        }


        //........................................x.............................................x......................................x........................................x........................x

        public async Task<ProfessionalTax> CreateProfessionalTax(ProfessionalTax professionalTax)
        {
            var result = await _SD_NemoDbContext.AddAsync(professionalTax);
            _SD_NemoDbContext.SaveChanges();
            return professionalTax;
        }

        public List<ProfessionalTax> ProfessionalTaxList()
        {
            var result = _SD_NemoDbContext;
            return result.ProfessionalTaxes.ToList();
        }

        public async Task<ProfessionalTax> ProfessionalTaxById(Guid guidprofessionalTaxId)
        {

            var professionalTax = await _SD_NemoDbContext.ProfessionalTaxes.FindAsync(guidprofessionalTaxId);
           
            return professionalTax;

        }
        public async Task<ProfessionalTax> ProfessionalTaxUpdate(ProfessionalTax professionalTax)
        {
            _SD_NemoDbContext.Entry(professionalTax).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return professionalTax;
        }

        public async Task<bool> DeleteProfessionalTax(Guid guidprofessionalTaxId)
        {
            var professionalTaxToDelet = await _SD_NemoDbContext.ProfessionalTaxes.FirstOrDefaultAsync(x => x.Id == guidprofessionalTaxId);
            var result = _SD_NemoDbContext.ProfessionalTaxes.Remove(professionalTaxToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




        /////..............x.....................x......................x....................x....................x.....................x







        public async Task<ProfessionalTaxSlab> CreateProfessionalTaxSlab(ProfessionalTaxSlab professionalTaxSlab)
        {
            var result = await _SD_NemoDbContext.AddAsync(professionalTaxSlab);
            _SD_NemoDbContext.SaveChanges();
            return professionalTaxSlab;
        }

        public List<ProfessionalTaxSlab> ProfessionalTaxSlabList()
        {
            var result = _SD_NemoDbContext;
            return result.ProfessionalTaxSlabs.ToList();
        }

        public async Task<ProfessionalTaxSlab> ProfessionalTaxSlabById(Guid guidprofessionalTaxSlabId)
        {

            var professionalTaxSlab = await _SD_NemoDbContext.ProfessionalTaxSlabs.FindAsync(guidprofessionalTaxSlabId);

            return professionalTaxSlab;

        }
        public async Task<ProfessionalTaxSlab> ProfessionalTaxSlabUpdate(ProfessionalTaxSlab professionalTaxSlab)
        {
            _SD_NemoDbContext.Entry(professionalTaxSlab).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return professionalTaxSlab;
        }

        public async Task<bool> DeleteProfessionalTaxSlab(Guid guidprofessionalTaxSlabId)
        {
            var professionalTaxSlabToDelet = await _SD_NemoDbContext.ProfessionalTaxSlabs.FirstOrDefaultAsync(x => x.Id == guidprofessionalTaxSlabId);
            var result = _SD_NemoDbContext.ProfessionalTaxSlabs.Remove(professionalTaxSlabToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




    }
}
