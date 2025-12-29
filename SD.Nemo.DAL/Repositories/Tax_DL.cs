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

        public async Task<List<TDSStandardDeduction>> GetActiveStandardDeductionsWithSlabsAsync()
        {
            return await _SD_NemoDbContext.TDSStandardDeductions
                .AsNoTracking()
                .Include(x => x.TDSSlabsSettings)
                .Where(x => x.Status == 1)
                .OrderByDescending(x => x.EffectiveDate)
                .ToListAsync();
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
            return result.TDSSlabsSettings
                .ToList();


        }

        public async Task<TDSSlabsSetting> TDSSlabsSettingListById(Guid TDSSlabsSettingID)
        {

            var professionalTax = await _SD_NemoDbContext.TDSSlabsSettings
                               .Include(x => x.TDSStandardDeduction)
                .FirstOrDefaultAsync(x => x.TDSSlabsSettingID == TDSSlabsSettingID);


            return professionalTax;

        }
        public async Task<TDSSlabsSetting> TDSSlabsSettingUpdate(TDSSlabsSetting tDSStandardDeductions)
        {
            _SD_NemoDbContext.Entry(tDSStandardDeductions).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return tDSStandardDeductions;
        }


        //---------------------------------------------
        //public async Task<List<EmployeeDetailTDSResponseDto>> GetEmployeeSalarySummaryAsync(Guid financialYearId)
        //{
        //    var rawData = await (
        //        from emp in _SD_NemoDbContext.EmployeeBasicDetails

        //        join sal in _SD_NemoDbContext.Salaries
        //            .Where(s => s.UtilityFinancialYearId == financialYearId)
        //            on emp.EmployeeId equals sal.EmployeeId

        //        join ctc in _SD_NemoDbContext.EmployeeCtcs
        //            .Where(c => c.Status == 1)
        //            on emp.EmployeeId equals ctc.EmployeeId

        //        join dept in _SD_NemoDbContext.Departments
        //            on emp.DepartmentId equals dept.DepartmentId into deptGroup
        //        from dept in deptGroup.DefaultIfEmpty()

        //        join stat in _SD_NemoDbContext.EmployeeStatutoryIdentityNos
        //            on emp.EmployeeId equals stat.EmployeeId into statGroup
        //        from stat in statGroup.DefaultIfEmpty()

        //        select new
        //        {
        //            emp.EmployeeId,
        //            emp.EmployeeCode,
        //            emp.EmployeeFirstName,
        //            emp.EmployeeMiddleName,
        //            emp.EmployeeLastName,

        //            DepartmentName = dept.DepartmentName,
        //            AnnualCtc = ctc.CtcAmount,
        //            PanNumber = stat.EmployeePanno,

        //            SalaryAmount = sal.MonthlySalaryNetAmount
        //        }
        //    ).ToListAsync();

        //    var result = rawData
        //        .GroupBy(x => new
        //        {
        //            x.EmployeeId,
        //            x.EmployeeCode,
        //            x.EmployeeFirstName,
        //            x.EmployeeMiddleName,
        //            x.EmployeeLastName,
        //            x.DepartmentName,
        //            x.PanNumber
        //        })
        //        .Select(g =>
        //        {
        //            var annualCtc = g.Max(x => x.AnnualCtc);   // single valid CTC

        //            return new EmployeeDetailTDSResponseDto
        //            {
        //                EmployeeId = g.Key.EmployeeId,
        //                EmployeeCode = g.Key.EmployeeCode,
        //                Name = $"{g.Key.EmployeeFirstName} {g.Key.EmployeeMiddleName} {g.Key.EmployeeLastName}".Trim(),
        //                DepartmentName = g.Key.DepartmentName,

        //                AnnualSalary = annualCtc,
        //                MonthlySalary = annualCtc / 12,        // ✅ correct calculation
        //                ActualEarning = g.Sum(x => x.SalaryAmount),

        //                PanNumber = g.Key.PanNumber
        //            };
        //        })
        //        .OrderBy(x => x.EmployeeCode)
        //        .ToList();

        //    return result;
        //}



        //------------------------------------------
        public async Task<List<EmployeeDetailTDSResponseDto>> GetEmployeeSalarySummaryAsync(Guid financialYearId)
        {
            var rawData = await (
                from ctc in _SD_NemoDbContext.EmployeeCtcs

                    // ✅ ONLY ACTIVE CTC
                where ctc.Status == 1

                // ✅ ONLY EMPLOYEES HAVING TDS PAYHEAD
                where ctc.EmployeeCtcDetails.Any(d =>
                    d.PayHead.PayHeadName.Contains("TDS"))

                join emp in _SD_NemoDbContext.EmployeeBasicDetails
                    on ctc.EmployeeId equals emp.EmployeeId

                // ✅ LEFT JOIN SALARY (RETURN 0 IF NOT EXISTS)
                join sal in _SD_NemoDbContext.Salaries
                    .Where(s => s.UtilityFinancialYearId == financialYearId)
                    on emp.EmployeeId equals sal.EmployeeId into salGroup
                from sal in salGroup.DefaultIfEmpty()

                    // ✅ DEPARTMENT
                join dept in _SD_NemoDbContext.Departments
                    on emp.DepartmentId equals dept.DepartmentId into deptGroup
                from dept in deptGroup.DefaultIfEmpty()

                    // ✅ STATUTORY DETAILS
                join stat in _SD_NemoDbContext.EmployeeStatutoryIdentityNos
                    on emp.EmployeeId equals stat.EmployeeId into statGroup
                from stat in statGroup.DefaultIfEmpty()

                select new
                {
                    emp.EmployeeId,
                    emp.EmployeeCode,
                    emp.EmployeeFirstName,
                    emp.EmployeeMiddleName,
                    emp.EmployeeLastName,
                    DepartmentName = dept.DepartmentName,
                    MonthlyCtc = ctc.MonthlyCtcAmount,
                    AnnualCtc = ctc.CtcAmount,
                    PanNumber = stat.EmployeePanno,

                    // ✅ NULL SAFE SALARY
                    SalaryAmount = sal != null ? sal.MonthlySalaryNetAmount : 0
                }
            ).ToListAsync();

            var result = rawData
                .GroupBy(x => new
                {
                    x.EmployeeId,
                    x.EmployeeCode,
                    x.EmployeeFirstName,
                    x.EmployeeMiddleName,
                    x.EmployeeLastName,
                    x.DepartmentName,
                    x.MonthlyCtc,
                    x.AnnualCtc,
                    x.PanNumber
                })
                .Select(g => new EmployeeDetailTDSResponseDto
                {
                    EmployeeId = g.Key.EmployeeId,
                    EmployeeCode = g.Key.EmployeeCode,
                    Name = $"{g.Key.EmployeeFirstName} {g.Key.EmployeeMiddleName} {g.Key.EmployeeLastName}".Trim(),
                    DepartmentName = g.Key.DepartmentName,
                    MonthlySalary = g.Key.MonthlyCtc,
                    AnnualSalary = g.Key.AnnualCtc,

                    // ✅ SUM WILL BE 0 IF NO SALARY ROW
                    ActualEarning = g.Sum(x => x.SalaryAmount),
                    PanNumber = g.Key.PanNumber
                })
                .OrderBy(x => x.EmployeeCode)
                .ToList();

            return result;
        }


        //public async Task<List<EmployeeDetailTDSResponseDto>> GetEmployeeSalarySummaryAsync(Guid financialYearId)
        //{
        //    var rawData = await (
        //        from emp in _SD_NemoDbContext.EmployeeBasicDetails

        //            // ✅ Only employees who have salary in this financial year
        //        join sal in _SD_NemoDbContext.Salaries
        //            .Where(s => s.UtilityFinancialYearId == financialYearId)
        //            on emp.EmployeeId equals sal.EmployeeId

        //        // ✅ Only ACTIVE CTC
        //        join ctc in _SD_NemoDbContext.EmployeeCtcs
        //            .Where(c => c.Status == 1)
        //            on emp.EmployeeId equals ctc.EmployeeId

        //        join dept in _SD_NemoDbContext.Departments
        //            on emp.DepartmentId equals dept.DepartmentId into deptGroup
        //        from dept in deptGroup.DefaultIfEmpty()

        //        join stat in _SD_NemoDbContext.EmployeeStatutoryIdentityNos
        //            on emp.EmployeeId equals stat.EmployeeId into statGroup
        //        from stat in statGroup.DefaultIfEmpty()

        //        select new
        //        {
        //            emp.EmployeeId,
        //            emp.EmployeeCode,               // ✅ INCLUDED
        //            emp.EmployeeFirstName,
        //            emp.EmployeeMiddleName,
        //            emp.EmployeeLastName,
        //            DepartmentName = dept.DepartmentName,
        //            MonthlyCtc = ctc.MonthlyCtcAmount,
        //            AnnualCtc = ctc.CtcAmount,
        //            PanNumber = stat.EmployeePanno,
        //            SalaryAmount = sal.MonthlySalaryNetAmount
        //        }
        //    ).ToListAsync();

        //    // ✅ ONE ROW PER EMPLOYEE
        //    var result = rawData
        //        .GroupBy(x => new
        //        {
        //            x.EmployeeId,
        //            x.EmployeeCode,                 // ✅ GROUPED
        //            x.EmployeeFirstName,
        //            x.EmployeeMiddleName,
        //            x.EmployeeLastName,
        //            x.DepartmentName,
        //            x.MonthlyCtc,
        //            x.AnnualCtc,
        //            x.PanNumber
        //        })
        //        .Select(g => new EmployeeDetailTDSResponseDto
        //        {
        //            EmployeeId = g.Key.EmployeeId,
        //            EmployeeCode = g.Key.EmployeeCode, // ✅ MAPPED
        //            Name = $"{g.Key.EmployeeFirstName} {g.Key.EmployeeMiddleName} {g.Key.EmployeeLastName}".Trim(),
        //            DepartmentName = g.Key.DepartmentName,
        //            MonthlySalary = g.Key.MonthlyCtc,
        //            AnnualSalary = g.Key.AnnualCtc,
        //            ActualEarning = g.Sum(x => x.SalaryAmount),
        //            PanNumber = g.Key.PanNumber
        //        })
        //        .OrderBy(x => x.EmployeeCode)
        //        .ToList();

        //    return result;
        //}




        public async Task<(Guid Id, decimal? Amount)> GetLatestStandardDeductionAsync()
        {
            var latest = await _SD_NemoDbContext.TDSStandardDeductions
                 .Where(x => x.Status == 1)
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

        public async Task<EmployeeTDSHeader?> GetEmployeeTDSHeaderAsync(Guid employeeId, Guid FinancialYearID)
        {
            return await _SD_NemoDbContext.EmployeeTDSHeaders
                .FirstOrDefaultAsync(x => x.EmployeeID == employeeId && x.Status == 1 && x.UtilityFinancialYearId == FinancialYearID);
        }

        public async Task<List<EmployeeTDSSchedule>> GetEmployeeTDSSchedulesAsync(Guid headerId)
        {
            return await _SD_NemoDbContext.EmployeeTDSSchedules
                .Where(x => x.EmployeeTDSHeaderID == headerId)
                .OrderBy(x => x.MonthAndYear)
                .ToListAsync();
        }

        public async Task<List<EmployeeTDSSchedule>> GetPendingSchedulesAsync(Guid headerId)
        {
            return await _SD_NemoDbContext.EmployeeTDSSchedules
                .Where(x =>
                    x.EmployeeTDSHeaderID == headerId &&
                    x.TDSStatus != "Paid")
                .ToListAsync();
        }
        public void RemoveSchedules(List<EmployeeTDSSchedule> schedules)
        {
            _SD_NemoDbContext.EmployeeTDSSchedules.RemoveRange(schedules);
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
                .AsNoTracking()
                .Include(x => x.EmployeeTDSSchedules)
                .Include(x => x.EmployeeBasicDetails)
                            .ThenInclude(e => e.Department)
                .Where(x => x.EmployeeID == employeeId)
                .ToListAsync();
        }


        public async Task<List<EmployeeTDSHeader>> GetHeadersByFinancialYearAsync(Guid financialYearId)
        {
            return await _SD_NemoDbContext.EmployeeTDSHeaders
                .Include(x => x.EmployeeTDSSchedules)
                 .Include(x => x.EmployeeBasicDetails)
                .Where(x => x.UtilityFinancialYearId == financialYearId)
                .ToListAsync();
        }

        public async Task<List<EmployeeCtc>> GetEmployeeCtcByEmployeeIdAsync(Guid employeeId)
        {
            return await _SD_NemoDbContext.EmployeeCtcs
                .Include(x => x.EmployeeBasicDetail)
                .Where(x => x.EmployeeId == employeeId)
                .OrderBy(x => x.EffectiveDate)
                .ToListAsync();
        }

        public async Task<List<object>> GetDistinctFinancialYearsFromTDSAsync()
        {
            return await _SD_NemoDbContext.EmployeeTDSHeaders
                .Where(x => x.Status == 1)
                .Select(x => x.UtilityFinancialYear)
                .Where(fy => fy.Status == 1)
                .Distinct()
                .OrderByDescending(fy => fy.FinancialYearStarts)
                .Select(fy => new
                {
                    fy.UtilityFinancialYearId,
                    fy.FinancialYearStarts,
                    fy.FinancialYearEnds
                })
                .ToListAsync<object>();
        }

        public async Task<EmployeeCtc?> GetActiveEmployeeCtcAsync(Guid employeeId)
        {
            return await _SD_NemoDbContext.EmployeeCtcs
                .Where(x => x.EmployeeId == employeeId && x.Status == 1)
                .OrderByDescending(x => x.EffectiveDate)
                .FirstOrDefaultAsync();
        }

        public async Task<EmployeeCtcDetail?> GetTdsCtcDetailAsync(Guid employeeCtcId)
        {
            return await _SD_NemoDbContext.EmployeeCtcDetails
                .Include(x => x.PayHead)
                .Where(x =>
                    x.EmployeeCtcId == employeeCtcId &&
                   // x.Status == 1 &&
                    x.PayHead.PayHeadName == "TDS"
                )
                .FirstOrDefaultAsync();
        }

        public void UpdateEmployeeCtcDetail(EmployeeCtcDetail detail)
        {
            _SD_NemoDbContext.EmployeeCtcDetails.Update(detail);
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
