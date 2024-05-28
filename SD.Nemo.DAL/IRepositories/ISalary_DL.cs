using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ISalary_DL
    {
        Task<Salary> CreateSalary (Salary loan);
        List<Salary> SalaryList();
        Task<Salary> SalaryById(Guid guidSalaryId);

        Task<Salary> SalaryUpdate(Salary loan);

        Task<bool> DeleteSalary(Guid guidSalaryId);
    }
}
