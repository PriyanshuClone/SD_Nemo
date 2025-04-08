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
    public class EmployeeSelfService_DL : IEmployeeSelfService_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;

        public EmployeeSelfService_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;   

        }


       

        public async Task<EmployeeBasicDetail> GetEmployeeById(Guid employeeId)
        {
            var data = await _SD_NemoDbContext.EmployeeBasicDetails
                 .Include (e => e.EmployeePersonalDetails)
                .Include(e => e.EmployeeContactDetails)
               .Include(e => e.AddressDetailes)
               .ThenInclude(a => a.City)  
               .Include(e => e.AddressDetailes)
               .ThenInclude(a => a.State)  
              .Include(e => e.AddressDetailes)
              .ThenInclude(a => a.Country)
               .Include(e => e.EmployeeFamilyDetails).ThenInclude(d => d.EmployeeContactDetailsFamilies) 
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
            return data;
        }

        public async Task<bool> UpdateEmployee(EmployeeBasicDetail employee)
        {
            _SD_NemoDbContext.EmployeeBasicDetails.Update(employee);
            var data = await _SD_NemoDbContext.SaveChangesAsync() > 0;
            return data;
        }



        public async Task<(Salary salary, List<SalaryDetail> deductionDetails)> GetLastSalaryWithDeductionDetailsAsync(Guid employeeId)
        {
            var salary = await _SD_NemoDbContext.Salaries
                .Where(s => s.EmployeeId == employeeId)
                .OrderByDescending(s => s.CreatedDate)
                .FirstOrDefaultAsync();

            if (salary == null)
                return (null, null);

            var deductionDetails = await _SD_NemoDbContext.SalaryDetails
                .Where(sd => sd.SalaryID == salary.SalaryID)
                .Include(sd => sd.PayHead)
                .Where(sd => sd.PayHead.PayHeadType == "Deduction")
                .ToListAsync();

            return (salary, deductionDetails);
        }



        public async Task<string> GetStartFinancialYearAsync(Guid utilityFinancialYearId)
        {
            return await _SD_NemoDbContext.UtilityFinancialYears
                .Where(fy => fy.UtilityFinancialYearId == utilityFinancialYearId)
                .Select(fy => fy.FinancialYearStarts)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Salary>> GetSalariesForEmployeeFromDateAsync(Guid employeeId, DateTime fromDate)
        {
            return await _SD_NemoDbContext.Salaries
                .Where(s => s.EmployeeId == employeeId && s.CreatedDate >= fromDate && s.CreatedDate <= DateTime.Today)
                .ToListAsync();
        }











    }
}
