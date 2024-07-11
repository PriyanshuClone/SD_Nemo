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
    public class Salary_DL : ISalary_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Salary_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }

        public List<EmployeeBasicDetail> EmployeeDetails(Guid guidEmployeeId, string EmployeeCode, string AttendanceMonth)
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeBasicDetails.Where(X => X.EmployeeId == guidEmployeeId || X.EmployeeCode == EmployeeCode)
                .Include(ctc => ctc.EmployeeCtcs).ThenInclude(ctcD => ctcD.EmployeeCtcDetails).ThenInclude(P => P.PayHead).ThenInclude(G => G.PayHeadGroup)
                .Include(bd => bd.EmployeeBankDetails)
                .Include(at => at.EmployeeAttendances.Where(x => x.AttendanceMonth == AttendanceMonth))
                .Include(lp => lp.EmployeeLoanPayments).ThenInclude(lpD => lpD.Loan).ThenInclude(P => P.PayHead).ThenInclude(G => G.PayHeadGroup)
                .ToList();
        }

        public async Task<Salary> CreateSalary(Salary salary)
        {
            var result = await _SD_NemoDbContext.AddAsync(salary);
            _SD_NemoDbContext.SaveChanges();
            return salary;
        }


        public async Task<List<SalaryDetail>> CreateSalary(List<SalaryDetail> salaryDetails)
        {
            foreach (var Data in salaryDetails)
            {
                var result = await _SD_NemoDbContext.AddAsync(Data);
                _SD_NemoDbContext.SaveChanges();
            }

            return salaryDetails;
        }


        public async Task<List<SalaryLoanRecovery>> CreateSalary(List<SalaryLoanRecovery> salaryLoanRecoveries)
        {
            foreach (var Data in salaryLoanRecoveries)
            {
                var result = await _SD_NemoDbContext.AddAsync(Data);
                _SD_NemoDbContext.SaveChanges();
            }

            return salaryLoanRecoveries;
        }






        public List<Salary> SalaryList()
        {
            var result = _SD_NemoDbContext;
            return result.Salaries.Include(C => C.CompanyBranch).ThenInclude(Cu => Cu.Currency).Include(Ea => Ea.EmployeeAttendance).ToList();

           // return result.Salaries.Include(C => C.CompanyBranch).ThenInclude(Cu => Cu.Currency).Include(P => P.PayHead).Include(Ec => Ec.EmployeeCtcDetail).Include(El => El.EmployeeLoanRecovery).Include(Ea =>Ea.EmployeeAttendance).ToList();
        }
        public async Task<Salary> SalaryById(Guid guidSalaryId)
        {

            var Salarydto = await _SD_NemoDbContext.Salaries.Include(C => C.CompanyBranch).ThenInclude(Cu => Cu.Currency).Include(Ea => Ea.EmployeeAttendance).FirstOrDefaultAsync(x => x.SalaryID == guidSalaryId);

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
