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
    public class Salary_DL : ISalary_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Salary_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }


        public async Task<Salary> CreateSalary(Salary salary)
        {
            var result = await _SD_NemoDbContext.AddAsync(salary);
            _SD_NemoDbContext.SaveChanges();
            return salary;
        }

        public List<Salary> SalaryList()
        {
            var result = _SD_NemoDbContext;
            return result.Salaries.Include(C => C.CompanyBranch).ThenInclude(Cu => Cu.Currency).Include(P => P.PayHead).Include(Ec => Ec.EmployeeCtcDetail).Include(El => El.EmployeeLoanRecovery).Include(Ea =>Ea.EmployeeAttendance).ToList();
        }
        public async Task<Salary> SalaryById(Guid guidSalaryId)
        {

            var Salarydto = await _SD_NemoDbContext.Salaries.Include(C => C.CompanyBranch).ThenInclude(Cu => Cu.Currency).Include(P => P.PayHead).Include(Ec => Ec.EmployeeCtcDetail).Include(El => El.EmployeeLoanRecovery).Include(Ea => Ea.EmployeeAttendance).FirstOrDefaultAsync(x => x.SalaryID == guidSalaryId);

            return Salarydto;

        }
        public async Task<Salary> SalaryUpdate(Salary salary)
        {
            _SD_NemoDbContext.Entry(salary).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return salary;
        }

        public async Task<bool> DeleteSalary(Guid guidSalaryId)
        {
            var SalaryToDelet = await _SD_NemoDbContext.Salaries.FirstOrDefaultAsync(x => x.SalaryID == guidSalaryId);
            var result = _SD_NemoDbContext.Salaries.Remove(SalaryToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
